using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.Data;
using QuanLySinhVien.Models;

namespace QuanLySinhVien.Controllers;

[Authorize]
public class ChuyenCanController : Controller
{
    private readonly AppDbContext _db;

    public ChuyenCanController(AppDbContext db)
    {
        _db = db;
    }

    private int? LayGiangVienId()
    {
        var tenDangNhap = User.Identity?.Name;

        return _db.GiangViens
            .Where(x => x.NguoiDung != null &&
                        x.NguoiDung.TenDangNhap == tenDangNhap)
            .Select(x => (int?)x.Id)
            .FirstOrDefault();
    }

    private int? LaySinhVienId()
    {
        var tenDangNhap = User.Identity?.Name;

        return _db.SinhViens
            .Where(x => x.NguoiDung != null &&
                        x.NguoiDung.TenDangNhap == tenDangNhap)
            .Select(x => (int?)x.Id)
            .FirstOrDefault();
    }

    private void TaoSelectList(int? lopHocPhanId = null, int? sinhVienId = null)
    {
        var gvId = LayGiangVienId();

        if (gvId == null)
        {
            ViewBag.LopHocPhanId = new SelectList(new List<object>(), "Id", "Ten");
            ViewBag.SinhVienId = new SelectList(new List<object>(), "Id", "Ten");
            return;
        }

        var lopHocPhans = _db.LopHocPhans
            .Include(x => x.HocPhan)
            .Include(x => x.HocKy)
                .ThenInclude(x => x!.NamHoc)
            .Include(x => x.LichHocs)
            .Where(x => x.GiangVienId == gvId.Value)
            .ToList()
            .Select(x => new
            {
                x.Id,
                Ten = x.HocPhan!.TenHocPhan + " - " +
                      (x.LichHocs != null && x.LichHocs.Any()
                        ? string.Join("; ", x.LichHocs.OrderBy(l => l.NgayHoc).ThenBy(l => l.TietBatDau)
                            .Select(l => l.Thu + " " + (l.NgayHoc.HasValue ? l.NgayHoc.Value.ToString("dd/MM/yyyy") : "") + " tiết " + l.TietBatDau + "-" + l.TietKetThuc))
                        : x.Thu + " " + (x.NgayHoc.HasValue ? x.NgayHoc.Value.ToString("dd/MM/yyyy") : ""))
            })
            .ToList();

        ViewBag.LopHocPhanId = new SelectList(lopHocPhans, "Id", "Ten", lopHocPhanId);

        var sinhVienIds = _db.DangKyHocPhans
            .Include(x => x.LopHocPhan)
            .Where(x => x.TrangThai == TrangThaiDangKy.DaDangKy)
            .Where(x => x.LopHocPhan != null &&
                        x.LopHocPhan.GiangVienId == gvId.Value)
            .Select(x => x.SinhVienId)
            .Distinct()
            .ToList();

        var sinhViens = _db.SinhViens
            .Where(x => sinhVienIds.Contains(x.Id))
            .OrderBy(x => x.HoTen)
            .Select(x => new
            {
                x.Id,
                Ten = x.HoTen + " - " + x.MSSV
            })
            .ToList();

        ViewBag.SinhVienId = new SelectList(sinhViens, "Id", "Ten", sinhVienId);
    }

    public IActionResult Index()
    {
        var ds = _db.ChuyenCans
            .Include(x => x.SinhVien)
            .Include(x => x.LopHocPhan)
                .ThenInclude(x => x!.HocPhan)
            .Include(x => x.LopHocPhan)
                .ThenInclude(x => x!.LichHocs)
            .AsQueryable();

        if (User.IsInRole("GiangVien"))
        {
            var gvId = LayGiangVienId();

            if (gvId == null)
                return View(new List<ChuyenCan>());

            ds = ds.Where(x => x.LopHocPhan != null &&
                               x.LopHocPhan.GiangVienId == gvId.Value);
        }

        if (User.IsInRole("SinhVien"))
        {
            var svId = LaySinhVienId();

            if (svId == null)
                return View(new List<ChuyenCan>());

            ds = ds.Where(x => x.SinhVienId == svId.Value);
        }

        return View(ds.OrderByDescending(x => x.NgayDiemDanh).ToList());
    }

    [Authorize(Roles = "GiangVien")]
    public IActionResult DiemDanh()
    {
        TaoSelectList();
        return View(new ChuyenCan
        {
            NgayDiemDanh = DateTime.Today
        });
    }

    [HttpPost]
    [Authorize(Roles = "GiangVien")]
    public IActionResult DiemDanh(ChuyenCan model)
    {
        var gvId = LayGiangVienId();

        if (gvId == null)
        {
            TempData["Loi"] = "Không tìm thấy thông tin giảng viên.";
            TaoSelectList(model.LopHocPhanId, model.SinhVienId);
            return View(model);
        }

        var lopHp = _db.LopHocPhans
            .FirstOrDefault(x =>
                x.Id == model.LopHocPhanId &&
                x.GiangVienId == gvId.Value);

        if (lopHp == null)
            ModelState.AddModelError("LopHocPhanId", "Bạn chỉ được điểm danh lớp học phần mình phụ trách.");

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

        var cu = _db.ChuyenCans.FirstOrDefault(x =>
            x.SinhVienId == model.SinhVienId &&
            x.LopHocPhanId == model.LopHocPhanId &&
            x.NgayDiemDanh.Date == model.NgayDiemDanh.Date);

        if (cu == null)
        {
            _db.ChuyenCans.Add(model);
        }
        else
        {
            cu.TrangThai = model.TrangThai;
            cu.GhiChu = model.GhiChu;
        }

        _db.SaveChanges();

        TempData["ThongBao"] = "Lưu điểm danh thành công.";
        return RedirectToAction(nameof(Index));
    }
}