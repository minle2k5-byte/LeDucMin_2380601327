using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.Data;
using QuanLySinhVien.Models;

namespace QuanLySinhVien.Controllers;

[Authorize]
public class DiemController : Controller
{
    private readonly AppDbContext _db;

    public DiemController(AppDbContext db)
    {
        _db = db;
    }

    private int? LayGiangVienDangNhapId()
    {
        var tenDangNhap = User.Identity?.Name;

        var nguoiDungId = _db.NguoiDungs
            .Where(x => x.TenDangNhap == tenDangNhap)
            .Select(x => (int?)x.Id)
            .FirstOrDefault();

        if (nguoiDungId == null)
            return null;

        return _db.GiangViens
            .Where(x => !x.DaXoa && x.NguoiDungId == nguoiDungId.Value)
            .Select(x => (int?)x.Id)
            .FirstOrDefault();
    }

    private IQueryable<LopHocPhan> LayLopHocPhanDuocNhapDiem()
    {
        var lopHocPhans = _db.LopHocPhans
            .Include(x => x.HocPhan)
            .Include(x => x.HocKy)
                .ThenInclude(x => x!.NamHoc)
            .Include(x => x.LichHocs)
            .AsQueryable();

        if (User.IsInRole("GiangVien"))
        {
            var giangVienId = LayGiangVienDangNhapId();

            if (giangVienId == null)
                return lopHocPhans.Where(x => false);

            lopHocPhans = lopHocPhans.Where(x => x.GiangVienId == giangVienId.Value);
        }

        return lopHocPhans;
    }

    private void TaoSelectList(int? lopHocPhanId = null, int? sinhVienId = null)
    {
        var lopHocPhans = LayLopHocPhanDuocNhapDiem()
            .ToList()
            .Select(x => new
            {
                x.Id,
                Ten = x.HocPhan!.TenHocPhan + " - " +
                      (x.LichHocs != null && x.LichHocs.Any()
                        ? string.Join("; ", x.LichHocs.OrderBy(l => l.NgayHoc).ThenBy(l => l.TietBatDau)
                            .Select(l => l.Thu + " " + (l.NgayHoc.HasValue ? l.NgayHoc.Value.ToString("dd/MM/yyyy") : "") + " tiết " + l.TietBatDau + "-" + l.TietKetThuc))
                        : x.Thu + (x.NgayHoc.HasValue ? " " + x.NgayHoc.Value.ToString("dd/MM/yyyy") : ""))
            })
            .ToList();

        ViewBag.LopHocPhanId = new SelectList(lopHocPhans, "Id", "Ten", lopHocPhanId);

        var sinhViens = _db.SinhViens
            .Include(x => x.Lop)
            .Where(x => !x.DaXoa)
            .AsQueryable();

        // Giảng viên chỉ được chọn sinh viên đã đăng ký các lớp học phần do chính giảng viên phụ trách.
        if (User.IsInRole("GiangVien"))
        {
            var giangVienId = LayGiangVienDangNhapId();

            if (giangVienId == null)
            {
                sinhViens = sinhViens.Where(x => false);
            }
            else
            {
                var sinhVienIds = _db.DangKyHocPhans
                    .Include(x => x.LopHocPhan)
                    .Where(x => x.TrangThai == TrangThaiDangKy.DaDangKy)
                    .Where(x => x.LopHocPhan != null && x.LopHocPhan.GiangVienId == giangVienId.Value)
                    .Select(x => x.SinhVienId)
                    .Distinct();

                sinhViens = sinhViens.Where(x => sinhVienIds.Contains(x.Id));
            }
        }

        ViewBag.SinhVienId = new SelectList(
            sinhViens
                .OrderBy(x => x.HoTen)
                .Select(x => new
                {
                    x.Id,
                    Ten = x.HoTen + " - " + x.MSSV
                })
                .ToList(),
            "Id",
            "Ten",
            sinhVienId
        );
    }

    [Authorize]
    public IActionResult Index()
    {
        IQueryable<Diem> ds = _db.Diems
            .Include(x => x.SinhVien)
            .Include(x => x.LopHocPhan)
                .ThenInclude(x => x!.HocPhan)
            .Include(x => x.LopHocPhan)
                .ThenInclude(x => x!.HocKy)
                    .ThenInclude(x => x!.NamHoc)
            .Include(x => x.LopHocPhan)
                .ThenInclude(x => x!.LichHocs);

        if (User.IsInRole("GiangVien"))
        {
            var giangVienId = LayGiangVienDangNhapId();

            if (giangVienId == null)
                return View(new List<Diem>());

            ds = ds.Where(x =>
                _db.LopHocPhans
                    .Where(l => l.GiangVienId == giangVienId.Value)
                    .Select(l => l.Id)
                    .Contains(x.LopHocPhanId));
        }

        if (User.IsInRole("SinhVien"))
        {
            var tenDangNhap = User.Identity?.Name;

            var sinhVienId = _db.SinhViens
                .Where(s => s.NguoiDung != null &&
                            s.NguoiDung.TenDangNhap == tenDangNhap)
                .Select(s => (int?)s.Id)
                .FirstOrDefault();

            if (sinhVienId == null)
                return View(new List<Diem>());

            ds = ds.Where(x => x.SinhVienId == sinhVienId.Value);
        }

        var data = ds
            .OrderBy(x => x.SinhVien!.HoTen)
            .ToList();

        ViewBag.Dem = data.Count;

        return View(data);
    }

    [Authorize(Roles = "GiangVien")]
    public IActionResult Nhap()
    {
        TaoSelectList();
        return View(new Diem());
    }

    [HttpPost]
    [Authorize(Roles = "GiangVien")]
    public IActionResult Nhap(Diem model)
    {
        var lopHp = _db.LopHocPhans
            .Include(x => x.HocPhan)
            .FirstOrDefault(x => x.Id == model.LopHocPhanId);

        if (lopHp == null)
            ModelState.AddModelError("LopHocPhanId", "Lớp học phần không tồn tại.");

        if (User.IsInRole("GiangVien"))
        {
            var giangVienId = LayGiangVienDangNhapId();

            if (giangVienId == null || lopHp == null || lopHp.GiangVienId != giangVienId.Value)
                ModelState.AddModelError("LopHocPhanId", "Bạn chỉ được nhập điểm cho lớp học phần mình phụ trách.");
        }

        var daDangKy = _db.DangKyHocPhans.Any(x =>
     x.SinhVienId == model.SinhVienId &&
     x.LopHocPhanId == model.LopHocPhanId &&
     x.TrangThai == TrangThaiDangKy.DaDangKy);

        if (!daDangKy)
            ModelState.AddModelError("SinhVienId", "Sinh viên chưa đăng ký lớp học phần này.");

        if (!ModelState.IsValid)
        {
            TaoSelectList(model.LopHocPhanId, model.SinhVienId);
            return View(model);
        }

        var cu = _db.Diems.FirstOrDefault(x =>
            x.SinhVienId == model.SinhVienId &&
            x.LopHocPhanId == model.LopHocPhanId);

        if (cu == null)
        {
            _db.Diems.Add(model);

            _db.AuditLogs.Add(new AuditLog
            {
                NguoiThucHien = User.Identity?.Name ?? "",
                HanhDong = "Nhập điểm",
                BangDuLieu = "Diem",
                DuLieuCu = "",
                DuLieuMoi = lopHp?.HocPhan?.TenHocPhan ?? "",
                ThoiGian = DateTime.Now
            });
        }
        else
        {
            var diemCu = cu.DiemTongKet;

            cu.DiemChuyenCan = model.DiemChuyenCan;
            cu.DiemGiuaKy = model.DiemGiuaKy;
            cu.DiemBaiTapCaNhan = model.DiemBaiTapCaNhan;
            cu.DiemCuoiKy = model.DiemCuoiKy;

            _db.AuditLogs.Add(new AuditLog
            {
                NguoiThucHien = User.Identity?.Name ?? "",
                HanhDong = "Cập nhật điểm",
                BangDuLieu = "Diem",
                DuLieuCu = $"{diemCu}",
                DuLieuMoi = $"{cu.DiemTongKet}",
                ThoiGian = DateTime.Now
            });
        }

        _db.SaveChanges();

        TempData["ThongBao"] = "Lưu điểm thành công.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "GiangVien")]
    public IActionResult DanhSachSinhVien()
    {
        var giangVienId = LayGiangVienDangNhapId();

        if (giangVienId == null)
            return View(new List<DangKyHocPhan>());

        var ds = _db.DangKyHocPhans
            .Include(x => x.SinhVien)
                .ThenInclude(x => x!.Lop)
            .Include(x => x.LopHocPhan)
                .ThenInclude(x => x!.HocPhan)
            .Include(x => x.LopHocPhan)
                .ThenInclude(x => x!.HocKy)
                    .ThenInclude(x => x!.NamHoc)
            .Include(x => x.LopHocPhan)
                .ThenInclude(x => x!.LichHocs)
            .Where(x => x.TrangThai == TrangThaiDangKy.DaDangKy)
            .Where(x => x.LopHocPhan != null && x.LopHocPhan.GiangVienId == giangVienId.Value)
            .OrderBy(x => x.LopHocPhan!.HocPhan!.TenHocPhan)
            .ThenBy(x => x.SinhVien!.HoTen)
            .ToList();

        return View(ds);
    }

    [Authorize(Roles = "SinhVien")]
    public IActionResult XemDiem()
    {
        return RedirectToAction(nameof(Index));
    }
}
