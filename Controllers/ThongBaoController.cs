using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.Data;
using QuanLySinhVien.Models;
namespace QuanLySinhVien.Controllers;
[Authorize]
public class ThongBaoController : Controller
{
    private readonly AppDbContext _db; public ThongBaoController(AppDbContext db){_db=db;}
    [Authorize]
    public IActionResult Index(string? tuKhoa)
    {
        var ds = _db.ThongBaos.AsQueryable();

        if (!string.IsNullOrEmpty(tuKhoa))
        {
            ds = ds.Where(x =>
                x.TieuDe.Contains(tuKhoa) ||
                x.NoiDung.Contains(tuKhoa));
        }

        ViewBag.TuKhoa = tuKhoa;

        if (User.IsInRole("SinhVien"))
        {
            var tenDangNhap = User.Identity?.Name;

            var sinhVien = _db.SinhViens
                .Include(x => x.NguoiDung)
                .FirstOrDefault(x =>
                    x.NguoiDung != null &&
                    x.NguoiDung.TenDangNhap == tenDangNhap);

            if (sinhVien != null)
            {
                var diemThap = _db.Diems
                    .Include(x => x.LopHocPhan)
                        .ThenInclude(x => x!.HocPhan)
                    .Where(x => x.SinhVienId == sinhVien.Id)
                    .AsEnumerable()
                    .Where(x => x.DiemTongKet < 5)
                    .ToList();

                ViewBag.DiemThap = diemThap;
            }
        }

        return View(ds.OrderByDescending(x => x.NgayGui).ToList());
    }
    [Authorize(Roles="Admin")]
    public IActionResult Them()=>View(new ThongBao{NguoiGui=User.Identity?.Name??"Admin"});
    [HttpPost, Authorize(Roles="Admin")]
    public IActionResult Them(ThongBao model){ 
        if(!ModelState.IsValid) 
            return View(model); 
        model.NguoiGui=User.Identity?.Name??"Admin";
        model.NgayGui=DateTime.Now; 
        _db.ThongBaos.Add(model); 
        _db.SaveChanges(); 
        return RedirectToAction(nameof(Index));}
    [Authorize(Roles="Admin")] 
    public IActionResult Sua(int id){ 
        var item=_db.ThongBaos.Find(id); 
        return item==null?NotFound():View(item);
    }
    [HttpPost, Authorize(Roles="Admin")] 
    public IActionResult Sua(ThongBao model){ 
        if(!ModelState.IsValid) 
            return View(model); 
        _db.Update(model);
        _db.SaveChanges();
        return RedirectToAction(nameof(Index));}
    public IActionResult ChiTiet(int id){ 
        var item=_db.ThongBaos.Find(id); 
        return item==null?NotFound():View(item);
    }
    [Authorize(Roles="Admin")] 
    public IActionResult Xoa(int id){ 
        var item=_db.ThongBaos.Find(id); 
        if(item!=null){
            _db.ThongBaos.Remove(item); 
            _db.SaveChanges();
        } 
        return RedirectToAction(nameof(Index));}
}
