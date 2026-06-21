using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.Data;
using QuanLySinhVien.Models;

namespace QuanLySinhVien.Controllers;

[Authorize]
public class LopController : Controller
{
    private readonly AppDbContext _db;

    public LopController(AppDbContext db)
    {
        _db = db;
    }

    void TaoSelectList()
    {
        ViewBag.KhoaId = new SelectList(_db.Khoas.ToList(), "Id", "TenKhoa");
    }

    public IActionResult Index()
    {
        var ds = _db.Lops
            .Include(x => x.Khoa)
            .Where(x => !x.DaXoa)
            .ToList();

        return View(ds);
    }

    [Authorize(Roles = "Admin")]
    public IActionResult Them()
    {
        TaoSelectList();
        return View(new Lop());
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public IActionResult Them(Lop model)
    {
        if (!ModelState.IsValid)
        {
            TaoSelectList();
            return View(model);
        }

        model.DaXoa = false;
        _db.Lops.Add(model);
        _db.SaveChanges();

        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public IActionResult Sua(int id)
    {
        var item = _db.Lops.FirstOrDefault(x => x.Id == id && !x.DaXoa);
        if (item == null)
            return NotFound();

        TaoSelectList();
        return View(item);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public IActionResult Sua(Lop model)
    {
        if (!ModelState.IsValid)
        {
            TaoSelectList();
            return View(model);
        }

        var item = _db.Lops.FirstOrDefault(x => x.Id == model.Id && !x.DaXoa);
        if (item == null)
            return NotFound();

        item.MaLop = model.MaLop;
        item.TenLop = model.TenLop;
        item.KhoaHoc = model.KhoaHoc;
        item.KhoaId = model.KhoaId;

        _db.SaveChanges();
        return RedirectToAction(nameof(Index));
    }

    public IActionResult ChiTiet(int id)
    {
        var item = _db.Lops
            .Include(x => x.Khoa)
            .Include(x => x.SinhViens.Where(sv => !sv.DaXoa))
            .FirstOrDefault(x => x.Id == id && !x.DaXoa);

        return item == null ? NotFound() : View(item);
    }

    [Authorize(Roles = "Admin")]
    public IActionResult Xoa(int id)
    {
        var item = _db.Lops.FirstOrDefault(x => x.Id == id && !x.DaXoa);
        if (item == null)
            return NotFound();

        item.DaXoa = true;
        _db.SaveChanges();

        TempData["ThongBao"] = "Đã ẩn lớp thành công.";
        return RedirectToAction(nameof(Index));
    }
}
