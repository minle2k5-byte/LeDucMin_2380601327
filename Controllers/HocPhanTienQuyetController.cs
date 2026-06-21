using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.Data;

namespace QuanLySinhVien.Controllers;

[Authorize]
public class HocPhanTienQuyetController : Controller
{
    private readonly AppDbContext _db;

    public HocPhanTienQuyetController(AppDbContext db)
    {
        _db = db;
    }

    public IActionResult Index()
    {
        var ds = _db.HocPhans
            .Where(x => x.DieuKienTienQuyet != null && x.DieuKienTienQuyet != "")
            .ToList();

        return View(ds);
    }
}