using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.Data;
using QuanLySinhVien.Models;

namespace QuanLySinhVien.Controllers.Api;

public class ThongBaoDto
{
    public string TieuDe { get; set; } = string.Empty;
    public string NoiDung { get; set; } = string.Empty;
    public string NguoiGui { get; set; } = "Admin";
    public DateTime NgayGui { get; set; } = DateTime.Now;
}

[Route("api/[controller]")]
[ApiController]
public class ThongBaoApiController : ControllerBase
{
    private readonly AppDbContext _db;
    public ThongBaoApiController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _db.ThongBaos.AsNoTracking().OrderByDescending(x => x.NgayGui).Select(x => new { x.Id, x.TieuDe, x.NoiDung, x.NguoiGui, x.NgayGui }).ToListAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _db.ThongBaos.AsNoTracking().Where(x => x.Id == id).Select(x => new { x.Id, x.TieuDe, x.NoiDung, x.NguoiGui, x.NgayGui }).FirstOrDefaultAsync();
        return item == null ? NotFound(new { message = "Không tìm thấy thông báo." }) : Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Create(ThongBaoDto dto)
    {
        var model = new ThongBao { TieuDe = dto.TieuDe, NoiDung = dto.NoiDung, NguoiGui = dto.NguoiGui, NgayGui = dto.NgayGui };
        _db.ThongBaos.Add(model); await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = model.Id }, new { model.Id, model.TieuDe, model.NoiDung, model.NguoiGui, model.NgayGui });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, ThongBaoDto dto)
    {
        var item = await _db.ThongBaos.FindAsync(id);
        if (item == null) return NotFound(new { message = "Không tìm thấy thông báo." });
        item.TieuDe = dto.TieuDe; item.NoiDung = dto.NoiDung; item.NguoiGui = dto.NguoiGui; item.NgayGui = dto.NgayGui;
        await _db.SaveChangesAsync(); return Ok(new { item.Id, item.TieuDe, item.NoiDung, item.NguoiGui, item.NgayGui });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _db.ThongBaos.FindAsync(id);
        if (item == null) return NotFound(new { message = "Không tìm thấy thông báo." });
        _db.ThongBaos.Remove(item); await _db.SaveChangesAsync(); return NoContent();
    }
}
