using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.Data;
using QuanLySinhVien.Models;
namespace QuanLySinhVien.Controllers;
[Authorize(Roles="Admin")]
public class KhoaController : Controller
{
    private readonly AppDbContext _db; public KhoaController(AppDbContext db){_db=db;}
    public IActionResult Index(string? tuKhoa){ var q=_db.Khoas.AsQueryable(); if(!string.IsNullOrWhiteSpace(tuKhoa)) q=q.Where(x=>x.MaKhoa.Contains(tuKhoa)||x.TenKhoa.Contains(tuKhoa)); ViewBag.TuKhoa=tuKhoa; return View(q.ToList()); }
    public IActionResult Them()=>View(new Khoa());
    [HttpPost] public IActionResult Them(Khoa model){ if(!ModelState.IsValid) return View(model); _db.Khoas.Add(model); _db.SaveChanges(); return RedirectToAction(nameof(Index));}
    public IActionResult Sua(int id){ var item=_db.Khoas.Find(id); return item==null?NotFound():View(item);}
    [HttpPost] public IActionResult Sua(Khoa model){ if(!ModelState.IsValid) return View(model); _db.Update(model); _db.SaveChanges(); return RedirectToAction(nameof(Index));}
    public IActionResult ChiTiet(int id){ var item=_db.Khoas.Include(x=>x.Lops).FirstOrDefault(x=>x.Id==id); return item==null?NotFound():View(item);}
    public IActionResult Xoa(int id){ var item=_db.Khoas.Find(id); if(item!=null){_db.Khoas.Remove(item); _db.SaveChanges();} return RedirectToAction(nameof(Index));}
}
