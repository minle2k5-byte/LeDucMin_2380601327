using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuanLySinhVien.Data;
namespace QuanLySinhVien.Controllers;
[Authorize(Roles="Admin")]
public class AuditLogController : Controller
{
    private readonly AppDbContext _db; public AuditLogController(AppDbContext db){_db=db;}
    public IActionResult Index()=>View(_db.AuditLogs.OrderByDescending(x=>x.ThoiGian).ToList());
}
