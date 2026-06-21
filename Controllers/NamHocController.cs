using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.Data;
using QuanLySinhVien.Models;

namespace QuanLySinhVien.Controllers;

[Authorize(Roles = "Admin")]
public class NamHocController : Controller
{
    private readonly AppDbContext _db;

    public NamHocController(AppDbContext db)
    {
        _db = db;
    }

    public IActionResult Index()
    {
        return View(_db.NamHocs.OrderByDescending(x => x.NgayBatDau).ToList());
    }

    public IActionResult Them()
    {
        return View(new NamHoc());
    }

    [HttpPost]
    public IActionResult Them(NamHoc model)
    {
        if (!ModelState.IsValid)
            return View(model);

        if (model.NgayKetThuc <= model.NgayBatDau)
        {
            ModelState.AddModelError("NgayKetThuc", "Ngày kết thúc phải sau ngày bắt đầu.");
            return View(model);
        }

        var biTrung = _db.NamHocs.Any(x =>
            x.NgayBatDau.Year == model.NgayBatDau.Year &&
            x.NgayKetThuc.Year == model.NgayKetThuc.Year);

        if (biTrung)
        {
            ModelState.AddModelError("", "Năm học này đã tồn tại.");
            return View(model);
        }

        _db.NamHocs.Add(model);
        _db.SaveChanges();

        _db.HocKys.AddRange(
            new HocKy { TenHocKy = "Học kỳ 1", NamHocId = model.Id, DangMoDangKy = false },
            new HocKy { TenHocKy = "Học kỳ 2", NamHocId = model.Id, DangMoDangKy = false },
            new HocKy { TenHocKy = "Học kỳ hè", NamHocId = model.Id, DangMoDangKy = false }
        );

        _db.SaveChanges();

        return RedirectToAction(nameof(Index));
    }

    public IActionResult Sua(int id)
    {
        var item = _db.NamHocs.Find(id);

        if (item == null)
            return NotFound();

        return View(item);
    }

    [HttpPost]
    public IActionResult Sua(NamHoc model)
    {
        if (!ModelState.IsValid)
            return View(model);

        if (model.NgayKetThuc <= model.NgayBatDau)
        {
            ModelState.AddModelError("NgayKetThuc", "Ngày kết thúc phải sau ngày bắt đầu.");
            return View(model);
        }

        _db.NamHocs.Update(model);
        _db.SaveChanges();

        return RedirectToAction(nameof(Index));
    }

    public IActionResult Xoa(int id)
    {
        var item = _db.NamHocs.FirstOrDefault(x => x.Id == id);

        if (item == null)
            return RedirectToAction(nameof(Index));

        var dangSuDung = _db.HocKys.Any(x => x.NamHocId == id);

        if (dangSuDung)
        {
            TempData["Loi"] = "Không thể xóa năm học vì đang có học kỳ/lớp học phần liên quan.";
            return RedirectToAction(nameof(Index));
        }

        _db.NamHocs.Remove(item);
        _db.SaveChanges();

        return RedirectToAction(nameof(Index));
    }
}
