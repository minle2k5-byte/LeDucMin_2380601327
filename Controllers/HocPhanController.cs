using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuanLySinhVien.Data;
using QuanLySinhVien.Models;

namespace QuanLySinhVien.Controllers;

[Authorize]
public class HocPhanController : Controller
{
    private readonly AppDbContext _db;

    public HocPhanController(AppDbContext db)
    {
        _db = db;
    }

    public IActionResult Index(string? tuKhoa)
    {
        var q = _db.HocPhans
            .Where(x => !x.DaXoa)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(tuKhoa))
        {
            q = q.Where(x =>
                x.MaHocPhan.Contains(tuKhoa) ||
                x.TenHocPhan.Contains(tuKhoa));
        }

        ViewBag.TuKhoa = tuKhoa;
        return View(q.ToList());
    }

    [Authorize(Roles = "Admin")]
    public IActionResult Them()
    {
        return View(new HocPhan());
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public IActionResult Them(HocPhan model)
    {
        if (!ModelState.IsValid)
            return View(model);

        model.DaXoa = false;
        _db.HocPhans.Add(model);
        _db.SaveChanges();

        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public IActionResult Sua(int id)
    {
        var item = _db.HocPhans.FirstOrDefault(x => x.Id == id && !x.DaXoa);
        return item == null ? NotFound() : View(item);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public IActionResult Sua(HocPhan model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var item = _db.HocPhans.FirstOrDefault(x => x.Id == model.Id && !x.DaXoa);
        if (item == null)
            return NotFound();

        item.MaHocPhan = model.MaHocPhan;
        item.TenHocPhan = model.TenHocPhan;
        item.SoTinChi = model.SoTinChi;
        item.SoTiet = model.SoTiet;
        item.DieuKienTienQuyet = model.DieuKienTienQuyet;

        _db.SaveChanges();
        return RedirectToAction(nameof(Index));
    }

    public IActionResult ChiTiet(int id)
    {
        var item = _db.HocPhans.FirstOrDefault(x => x.Id == id && !x.DaXoa);
        return item == null ? NotFound() : View(item);
    }

    [Authorize(Roles = "Admin")]
    public IActionResult Xoa(int id)
    {
        var item = _db.HocPhans.FirstOrDefault(x => x.Id == id && !x.DaXoa);
        if (item == null)
            return NotFound();

        item.DaXoa = true;
        _db.SaveChanges();

        TempData["ThongBao"] = "Đã ẩn học phần thành công.";
        return RedirectToAction(nameof(Index));
    }
}
