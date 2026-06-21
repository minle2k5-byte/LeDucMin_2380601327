using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.Data;
using QuanLySinhVien.Models;

namespace QuanLySinhVien.Controllers;


[Authorize(Roles = "Admin,GiangVien,SinhVien")]
public class LichThiController : Controller
{
    private readonly AppDbContext _db;

    public LichThiController(AppDbContext db)
    {
        _db = db;
    }

    void TaoSelectList()
    {
        ViewBag.HocPhanId = new SelectList(_db.HocPhans.ToList(), "Id", "TenHocPhan");
        ViewBag.GiangVienId = new SelectList(_db.GiangViens.ToList(), "Id", "HoTen");
    }


    [Authorize]
    public IActionResult Index()
    {
        IQueryable<LichThi> ds = _db.LichThis
            .Include(x => x.HocPhan)
            .Include(x => x.GiangVien);

        if (User.IsInRole("SinhVien"))
        {
            var tenDangNhap = User.Identity?.Name;

            var sinhVien = _db.SinhViens
                .Include(x => x.NguoiDung)
                .FirstOrDefault(x =>
                    x.NguoiDung != null &&
                    x.NguoiDung.TenDangNhap == tenDangNhap);

            if (sinhVien == null)
                return View(new List<LichThi>());

            var hocPhanIds = _db.DangKyHocPhans
                .Include(x => x.LopHocPhan)
                .Where(x =>
                    x.SinhVienId == sinhVien.Id &&
                    x.TrangThai == TrangThaiDangKy.DaDangKy)
                .Select(x => x.LopHocPhan!.HocPhanId)
                .Distinct()
                .ToList();

            ds = ds.Where(x => hocPhanIds.Contains(x.HocPhanId));
        }
        if (User.IsInRole("GiangVien"))
        {
            var tenDangNhap = User.Identity?.Name;

            var giangVien = _db.GiangViens
                .Include(x => x.NguoiDung)
                .FirstOrDefault(x =>
                    x.NguoiDung != null &&
                    x.NguoiDung.TenDangNhap == tenDangNhap);

            if (giangVien == null)
                return View(new List<LichThi>());

            ds = ds.Where(x => x.GiangVienId == giangVien.Id);
        }
        return View(ds.ToList());
    }


    [Authorize(Roles = "Admin")]
    public IActionResult Them()
    {
        TaoSelectList();
        return View(new LichThi());
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public IActionResult Them(LichThi model)
    {
        if (!ModelState.IsValid)
        {
            TaoSelectList();
            return View(model);
        }

        _db.LichThis.Add(model);
        _db.SaveChanges();

        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public IActionResult Sua(int id)
    {
        var item = _db.LichThis.Find(id);
        if (item == null) return NotFound();

        TaoSelectList();
        return View(item);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public IActionResult Sua(LichThi model)
    {
        if (!ModelState.IsValid)
        {
            TaoSelectList();
            return View(model);
        }

        _db.LichThis.Update(model);
        _db.SaveChanges();

        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public IActionResult Xoa(int id)
    {
        var item = _db.LichThis.Find(id);
        if (item != null)
        {
            _db.LichThis.Remove(item);
            _db.SaveChanges();
        }

        return RedirectToAction(nameof(Index));
    }
}