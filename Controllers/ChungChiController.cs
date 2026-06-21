using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.Data;
using QuanLySinhVien.Models;

namespace QuanLySinhVien.Controllers;

[Authorize]
public class ChungChiController : Controller
{
    private readonly AppDbContext _db;

    public ChungChiController(AppDbContext db)
    {
        _db = db;
    }

    public IActionResult Index()
    {
        var ds = _db.ChungChis
            .Include(x => x.SinhVien)
            .ToList();

        return View(ds);
    }

    [Authorize(Roles = "SinhVien")]
    public IActionResult Nop()
    {
        return View(new ChungChi());
    }

    [HttpPost]
    [Authorize(Roles = "SinhVien")]
    [HttpPost]
    [Authorize(Roles = "SinhVien")]
    public async Task<IActionResult> Nop(string tenChungChi, IFormFile tepDinhKem)
    {
        var tenDangNhap = User.Identity?.Name;

        var sinhVien = _db.SinhViens
            .Include(x => x.NguoiDung)
            .FirstOrDefault(x => x.NguoiDung != null &&
                                 x.NguoiDung.TenDangNhap == tenDangNhap);

        if (sinhVien == null)
            return RedirectToAction("Index", "Dashboard");

        var fileName = "";

        if (tepDinhKem != null && tepDinhKem.Length > 0)
        {
            var folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");

            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            fileName = Guid.NewGuid() + Path.GetExtension(tepDinhKem.FileName);

            var path = Path.Combine(folder, fileName);

            using var stream = new FileStream(path, FileMode.Create);
            await tepDinhKem.CopyToAsync(stream);
        }

        _db.ChungChis.Add(new ChungChi
        {
            SinhVienId = sinhVien.Id,
            TenChungChi = tenChungChi,
            NgayNop = DateTime.Now,
            TepDinhKem = fileName,
            TrangThai = "Chờ duyệt"
        });

        _db.SaveChanges();

        return RedirectToAction(nameof(Index));
    }
}