using QuanLySinhVien.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.Data;

namespace QuanLySinhVien.Controllers;

[Authorize(Roles = "Admin")]
public class DashboardController : Controller
{
    private readonly AppDbContext _db;

    public DashboardController(AppDbContext db)
    {
        _db = db;
    }

    public IActionResult Index()
    {
        ViewBag.TongSinhVien = _db.SinhViens.Count();
        ViewBag.TongGiangVien = _db.GiangViens.Count();
        ViewBag.TongLop = _db.Lops.Count();
        ViewBag.TongHocPhan = _db.HocPhans.Count();

        ViewBag.TongHocPhi = _db.HocPhis.Sum(x => (decimal?)x.SoTien) ?? 0;
        ViewBag.DaThanhToan = _db.HocPhis
            .Where(x => x.DaThanhToan)
            .Sum(x => (decimal?)x.SoTien) ?? 0;
        ViewBag.ChuaThanhToan = _db.HocPhis
            .Where(x => !x.DaThanhToan)
            .Sum(x => (decimal?)x.SoTien) ?? 0;

        ViewBag.Nam = _db.SinhViens.Count(x => x.GioiTinh == QuanLySinhVien.Models.GioiTinh.Nam);
        ViewBag.Nu = _db.SinhViens.Count(x => x.GioiTinh == QuanLySinhVien.Models.GioiTinh.Nu);

        var dsDiem = _db.Diems
            .Include(x => x.SinhVien)
            .Include(x => x.LopHocPhan)
                .ThenInclude(x => x!.HocPhan)
            .ToList();

        ViewBag.GPA = dsDiem.Any()
            ? Math.Round(dsDiem.Average(x => x.DiemTongKet), 2)
            : 0;

        ViewBag.SoCanhBao = dsDiem.Count(x => x.DiemTongKet < 5);

        ViewBag.TopDiem = dsDiem
            .OrderByDescending(x => x.DiemTongKet)
            .Take(5)
            .ToList();

        ViewBag.LichThiGanNhat = _db.LichThis
            .Include(x => x.HocPhan)
            .Include(x => x.GiangVien)
            .OrderBy(x => x.NgayThi)
            .Take(5)
            .ToList();

        ViewBag.ThongBaoMoi = _db.ThongBaos
            .OrderByDescending(x => x.NgayGui)
            .Take(5)
            .ToList();

        return View();
    }
}