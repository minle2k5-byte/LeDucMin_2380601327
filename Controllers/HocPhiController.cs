using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.Data;
using QuanLySinhVien.Models;

namespace QuanLySinhVien.Controllers;

[Authorize]
public class HocPhiController : Controller
{
    private readonly AppDbContext _db;

    public HocPhiController(AppDbContext db)
    {
        _db = db;
    }

    [Authorize]
    public IActionResult Index()
    {
        IQueryable<HocPhi> ds = _db.HocPhis
            .Include(x => x.SinhVien)
            .Include(x => x.HocKy)
                .ThenInclude(x => x!.NamHoc);

        if (User.IsInRole("SinhVien"))
        {
            var tenDangNhap = User.Identity?.Name;

            var sinhVien = _db.SinhViens
                .Include(x => x.NguoiDung)
                .FirstOrDefault(x =>
                    x.NguoiDung != null &&
                    x.NguoiDung.TenDangNhap == tenDangNhap);

            if (sinhVien == null)
                return View(new List<HocPhi>());

            ds = ds.Where(x => x.SinhVienId == sinhVien.Id);
        }

        return View(ds.ToList());
    }

    [Authorize(Roles = "Admin")]
    public IActionResult DoiTrangThai(int id)
    {
        var item = _db.HocPhis.Find(id);

        if (item != null)
        {
            item.DaThanhToan = !item.DaThanhToan;
            _db.SaveChanges();
        }

        return RedirectToAction(nameof(Index));
    }
}