using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.Data;
using QuanLySinhVien.Models;

namespace QuanLySinhVien.Controllers;

[Authorize]
public class GiangVienController : Controller
{
    private readonly AppDbContext _db;

    public GiangVienController(AppDbContext db)
    {
        _db = db;
    }

    void TaoSelectList()
    {
        ViewBag.KhoaId = new SelectList(_db.Khoas.ToList(), "Id", "TenKhoa");
    }

    public IActionResult Index(string? tuKhoa)
    {
        var q = _db.GiangViens
            .Include(x => x.Khoa)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(tuKhoa))
        {
            q = q.Where(x =>
                x.MaGV.Contains(tuKhoa) ||
                x.HoTen.Contains(tuKhoa) ||
                x.Email.Contains(tuKhoa) ||
                (x.Khoa != null && x.Khoa.TenKhoa.Contains(tuKhoa)));
        }

        ViewBag.TuKhoa = tuKhoa;

        return View(q.ToList());
    }
    [Authorize(Roles = "Admin")]
    public IActionResult MoLai(int id)
    {
        var item = _db.GiangViens.Find(id);

        if (item == null)
            return NotFound();

        item.DaXoa = false;
        _db.SaveChanges();

        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public IActionResult Them()
    {
        TaoSelectList();
        return View(new GiangVien());
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public IActionResult Them(GiangVien model)
    {
        if (!ModelState.IsValid)
        {
            TaoSelectList();
            return View(model);
        }

        model.DaXoa = false;
        _db.GiangViens.Add(model);
        _db.SaveChanges();

        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public IActionResult Sua(int id)
    {
        var item = _db.GiangViens.FirstOrDefault(x => x.Id == id && !x.DaXoa);
        if (item == null)
            return NotFound();

        TaoSelectList();
        return View(item);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public IActionResult Sua(GiangVien model)
    {
        if (!ModelState.IsValid)
        {
            TaoSelectList();
            return View(model);
        }

        var item = _db.GiangViens.FirstOrDefault(x => x.Id == model.Id && !x.DaXoa);
        if (item == null)
            return NotFound();

        item.MaGV = model.MaGV;
        item.HoTen = model.HoTen;
        item.Email = model.Email;
        item.ChuyenNganh = model.ChuyenNganh;
        item.KhoaId = model.KhoaId;
        item.NguoiDungId = model.NguoiDungId;

        _db.SaveChanges();
        return RedirectToAction(nameof(Index));
    }

    public IActionResult ChiTiet(int id)
    {
        var item = _db.GiangViens
            .Include(x => x.Khoa)
            .FirstOrDefault(x => x.Id == id && !x.DaXoa);

        return item == null ? NotFound() : View(item);
    }

    [Authorize(Roles = "Admin")]
    public IActionResult Xoa(int id)
    {
        var item = _db.GiangViens.FirstOrDefault(x => x.Id == id && !x.DaXoa);
        if (item == null)
            return NotFound();

        item.DaXoa = true;
        _db.SaveChanges();

        TempData["ThongBao"] = "Đã ẩn giảng viên thành công.";
        return RedirectToAction(nameof(Index));
    }
}
