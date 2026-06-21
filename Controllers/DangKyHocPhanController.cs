using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.Data;
using QuanLySinhVien.Models;

namespace QuanLySinhVien.Controllers;

[Authorize]
public class DangKyHocPhanController : Controller
{
    private readonly AppDbContext _db;

    public DangKyHocPhanController(AppDbContext db)
    {
        _db = db;
    }

    private SinhVien? LaySinhVienDangNhap()
    {
        var tenDangNhap = User.Identity?.Name;
        return _db.SinhViens
            .Include(x => x.NguoiDung)
            .FirstOrDefault(x => !x.DaXoa && x.NguoiDung != null && x.NguoiDung.TenDangNhap == tenDangNhap);
    }

    private static List<LichHoc> LayLich(LopHocPhan lop)
    {
        if (lop.LichHocs != null && lop.LichHocs.Any())
            return lop.LichHocs.ToList();

        return new List<LichHoc>
        {
            new LichHoc
            {
                LopHocPhanId = lop.Id,
                Thu = lop.Thu,
                TietBatDau = lop.TietBatDau,
                TietKetThuc = lop.TietKetThuc,
                PhongHoc = lop.PhongHoc,
                NgayHoc = lop.NgayHoc
            }
        };
    }

    private static bool TrungTiet(LichHoc a, LichHoc b)
    {
        return a.Thu == b.Thu && !(a.TietKetThuc < b.TietBatDau || a.TietBatDau > b.TietKetThuc);
    }

    public IActionResult Index()
    {
        var sinhVien = LaySinhVienDangNhap();

        var dsDaDangKy = _db.DangKyHocPhans
            .Include(x => x.SinhVien)
            .Include(x => x.LopHocPhan)!.ThenInclude(x => x!.HocPhan)
            .Include(x => x.LopHocPhan)!.ThenInclude(x => x!.HocKy)!.ThenInclude(x => x!.NamHoc)
            .Include(x => x.LopHocPhan)!.ThenInclude(x => x!.LichHocs)
            .Where(x => x.TrangThai == TrangThaiDangKy.DaDangKy)
            .AsQueryable();

        if (User.IsInRole("SinhVien"))
        {
            if (sinhVien == null)
            {
                TempData["Loi"] = "Không tìm thấy thông tin sinh viên. Hãy kiểm tra tài khoản đã được gắn với sinh viên chưa.";
                ViewBag.DanhSachDaDangKy = new List<DangKyHocPhan>();
            }
            else
            {
                ViewBag.DanhSachDaDangKy = dsDaDangKy
                    .Where(x => x.SinhVienId == sinhVien.Id)
                    .OrderByDescending(x => x.NgayDangKy)
                    .ToList();
            }
        }
        else
        {
            ViewBag.DanhSachDaDangKy = dsDaDangKy.OrderByDescending(x => x.NgayDangKy).ToList();
        }

        var dsMonMo = _db.LopHocPhans
            .Include(x => x.HocPhan)
            .Include(x => x.GiangVien)
            .Include(x => x.HocKy)!.ThenInclude(x => x!.NamHoc)
            .Include(x => x.LichHocs)
            .Where(x => x.NgayMoDangKy.HasValue && x.NgayDongDangKy.HasValue &&
                        x.NgayMoDangKy.Value.Date <= x.NgayDongDangKy.Value.Date &&
                        x.HocKy != null && x.HocKy.DangMoDangKy &&
                        x.HocKy.NamHoc != null && x.HocKy.NamHoc.DangMo)
            .ToList()
            .Where(x => LayLich(x).Any(l => !l.NgayHoc.HasValue || x.NgayDongDangKy!.Value.Date < l.NgayHoc.Value.Date))
            .ToList();

        return View(dsMonMo);
    }

    [Authorize(Roles = "Admin,SinhVien")]
    public IActionResult DangKy(int id, int? sinhVienId)
    {
        int svId;

        if (User.IsInRole("SinhVien"))
        {
            var sinhVien = LaySinhVienDangNhap();
            if (sinhVien == null)
            {
                TempData["Loi"] = "Không tìm thấy thông tin sinh viên. Hãy kiểm tra tài khoản đã được gắn với sinh viên chưa.";
                return RedirectToAction(nameof(Index));
            }
            svId = sinhVien.Id;
        }
        else
        {
            if (sinhVienId == null)
            {
                TempData["Loi"] = "Admin cần chọn sinh viên trước khi đăng ký.";
                return RedirectToAction(nameof(Index));
            }
            svId = sinhVienId.Value;
        }

        var lopHp = _db.LopHocPhans
            .Include(x => x.HocPhan)
            .Include(x => x.HocKy)!.ThenInclude(x => x!.NamHoc)
            .Include(x => x.LichHocs)
            .FirstOrDefault(x => x.Id == id);

        if (lopHp == null)
            return NotFound();

        var today = DateTime.Today;

        if (lopHp.HocKy == null || !lopHp.HocKy.DangMoDangKy)
        {
            TempData["Loi"] = "Học kỳ này chưa mở đăng ký.";
            return RedirectToAction(nameof(Index));
        }

        if (lopHp.HocKy.NamHoc == null || !lopHp.HocKy.NamHoc.DangMo)
        {
            TempData["Loi"] = "Năm học này chưa mở.";
            return RedirectToAction(nameof(Index));
        }

        if (lopHp.NgayMoDangKy.HasValue && today < lopHp.NgayMoDangKy.Value.Date)
        {
            TempData["Loi"] = "Học phần chưa đến thời gian mở đăng ký.";
            return RedirectToAction(nameof(Index));
        }

        if (lopHp.NgayDongDangKy.HasValue && today > lopHp.NgayDongDangKy.Value.Date)
        {
            TempData["Loi"] = "Học phần đã hết hạn đăng ký.";
            return RedirectToAction(nameof(Index));
        }

        var dangKyCu = _db.DangKyHocPhans.FirstOrDefault(x => x.SinhVienId == svId && x.LopHocPhanId == id);
        if (dangKyCu != null && dangKyCu.TrangThai == TrangThaiDangKy.DaDangKy)
        {
            TempData["Loi"] = "Bạn đã đăng ký học phần này.";
            return RedirectToAction(nameof(Index));
        }

        var daTrungMon = _db.DangKyHocPhans
            .Include(x => x.LopHocPhan)
            .Any(x => x.SinhVienId == svId && x.TrangThai == TrangThaiDangKy.DaDangKy &&
                      x.LopHocPhan != null && x.LopHocPhan.HocKyId == lopHp.HocKyId &&
                      x.LopHocPhan.HocPhanId == lopHp.HocPhanId);

        var lichMoi = LayLich(lopHp);
        var lopDaDangKy = _db.DangKyHocPhans
            .Include(x => x.LopHocPhan)!.ThenInclude(x => x!.LichHocs)
            .Where(x => x.SinhVienId == svId && x.TrangThai == TrangThaiDangKy.DaDangKy &&
                        x.LopHocPhan != null && x.LopHocPhan.HocKyId == lopHp.HocKyId)
            .Select(x => x.LopHocPhan!)
            .ToList();

        var trungLich = lopDaDangKy.Any(lopCu => LayLich(lopCu).Any(lichCu => lichMoi.Any(lich => TrungTiet(lich, lichCu))));

        var tongTinChi = _db.DangKyHocPhans
            .Include(x => x.LopHocPhan)!.ThenInclude(x => x!.HocPhan)
            .Where(x => x.SinhVienId == svId && x.TrangThai == TrangThaiDangKy.DaDangKy &&
                        x.LopHocPhan != null && x.LopHocPhan.HocKyId == lopHp.HocKyId)
            .Sum(x => x.LopHocPhan!.HocPhan!.SoTinChi);

        if (daTrungMon)
        {
            TempData["Loi"] = "Bạn đã đăng ký học phần này trong học kỳ hiện tại.";
        }
        else if (trungLich)
        {
            TempData["Loi"] = "Không thể đăng ký vì trùng lịch học.";
        }
        else if (tongTinChi + (lopHp.HocPhan?.SoTinChi ?? 0) > 24)
        {
            TempData["Loi"] = "Không thể đăng ký quá 24 tín chỉ trong một học kỳ.";
        }
        else
        {
            if (dangKyCu == null)
            {
                _db.DangKyHocPhans.Add(new DangKyHocPhan
                {
                    SinhVienId = svId,
                    LopHocPhanId = id,
                    NgayDangKy = DateTime.Now,
                    TrangThai = TrangThaiDangKy.DaDangKy
                });
            }
            else
            {
                dangKyCu.NgayDangKy = DateTime.Now;
                dangKyCu.TrangThai = TrangThaiDangKy.DaDangKy;
            }

            _db.SaveChanges();
            CapNhatHocPhi(svId, lopHp.HocKyId);
            GhiAudit("Đăng ký học phần", "DangKyHocPhan", "", lopHp.HocPhan?.TenHocPhan ?? "");
            TempData["ThongBao"] = "Đăng ký học phần thành công.";
        }

        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin,SinhVien")]
    public IActionResult Huy(int id)
    {
        var item = _db.DangKyHocPhans
            .Include(x => x.LopHocPhan)!.ThenInclude(x => x!.HocPhan)
            .FirstOrDefault(x => x.Id == id);

        if (item == null)
            return RedirectToAction(nameof(Index));

        if (User.IsInRole("SinhVien"))
        {
            var sinhVien = LaySinhVienDangNhap();
            if (sinhVien == null || item.SinhVienId != sinhVien.Id)
            {
                TempData["Loi"] = "Bạn không được hủy học phần của sinh viên khác.";
                return RedirectToAction(nameof(Index));
            }
        }

        if (item.TrangThai == TrangThaiDangKy.DaHuy)
        {
            TempData["Loi"] = "Học phần này đã được hủy trước đó.";
            return RedirectToAction(nameof(Index));
        }

        item.TrangThai = TrangThaiDangKy.DaHuy;
        _db.SaveChanges();

        if (item.LopHocPhan != null)
            CapNhatHocPhi(item.SinhVienId, item.LopHocPhan.HocKyId);

        GhiAudit("Hủy học phần", "DangKyHocPhan", item.LopHocPhan?.HocPhan?.TenHocPhan ?? "", "Đã hủy");
        TempData["ThongBao"] = "Hủy học phần thành công.";
        return RedirectToAction(nameof(Index));
    }

    private void CapNhatHocPhi(int sinhVienId, int hocKyId)
    {
        const decimal donGiaTinChi = 1300000;

        var tongTinChi = _db.DangKyHocPhans
            .Include(x => x.LopHocPhan)!.ThenInclude(x => x!.HocPhan)
            .Where(x => x.SinhVienId == sinhVienId && x.TrangThai == TrangThaiDangKy.DaDangKy &&
                        x.LopHocPhan != null && x.LopHocPhan.HocKyId == hocKyId)
            .Sum(x => x.LopHocPhan!.HocPhan!.SoTinChi);

        var hocPhi = _db.HocPhis.FirstOrDefault(x => x.SinhVienId == sinhVienId && x.HocKyId == hocKyId);
        if (hocPhi == null)
        {
            hocPhi = new HocPhi
            {
                SinhVienId = sinhVienId,
                HocKyId = hocKyId,
                DonGiaTinChi = donGiaTinChi
            };
            _db.HocPhis.Add(hocPhi);
        }

        hocPhi.TongTinChi = tongTinChi;
        hocPhi.SoTien = tongTinChi * donGiaTinChi;
        _db.SaveChanges();
    }

    private void GhiAudit(string hanhDong, string bangDuLieu, string duLieuCu, string duLieuMoi)
    {
        _db.AuditLogs.Add(new AuditLog
        {
            NguoiThucHien = User.Identity?.Name ?? "",
            HanhDong = hanhDong,
            BangDuLieu = bangDuLieu,
            DuLieuCu = duLieuCu,
            DuLieuMoi = duLieuMoi,
            ThoiGian = DateTime.Now
        });
        _db.SaveChanges();
    }
}
