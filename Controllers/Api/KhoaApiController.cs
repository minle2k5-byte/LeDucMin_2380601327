using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.Data;
using QuanLySinhVien.Models;

namespace QuanLySinhVien.Controllers.Api;

public class KhoaDto
{
    public string MaKhoa { get; set; } = string.Empty;
    public string TenKhoa { get; set; } = string.Empty;
    public string? MoTa { get; set; }
}

[Route("api/[controller]")]
[ApiController]
public class KhoaApiController : ControllerBase
{
    private readonly AppDbContext _db;
    public KhoaApiController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _db.Khoas.AsNoTracking().OrderBy(x => x.MaKhoa).Select(x => new { x.Id, x.MaKhoa, x.TenKhoa, x.MoTa }).ToListAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _db.Khoas.AsNoTracking().Where(x => x.Id == id).Select(x => new { x.Id, x.MaKhoa, x.TenKhoa, x.MoTa }).FirstOrDefaultAsync();
        return item == null ? NotFound(new { message = "Không tìm thấy khoa." }) : Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Create(KhoaDto dto)
    {
        if (await _db.Khoas.AnyAsync(x => x.MaKhoa == dto.MaKhoa)) return BadRequest(new { message = "Mã khoa đã tồn tại." });
        var model = new Khoa { MaKhoa = dto.MaKhoa, TenKhoa = dto.TenKhoa, MoTa = dto.MoTa };
        _db.Khoas.Add(model);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = model.Id }, new { model.Id, model.MaKhoa, model.TenKhoa, model.MoTa });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, KhoaDto dto)
    {
        var item = await _db.Khoas.FindAsync(id);
        if (item == null) return NotFound(new { message = "Không tìm thấy khoa." });
        if (await _db.Khoas.AnyAsync(x => x.Id != id && x.MaKhoa == dto.MaKhoa)) return BadRequest(new { message = "Mã khoa đã tồn tại." });
        item.MaKhoa = dto.MaKhoa; item.TenKhoa = dto.TenKhoa; item.MoTa = dto.MoTa;
        await _db.SaveChangesAsync();
        return Ok(new { item.Id, item.MaKhoa, item.TenKhoa, item.MoTa });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _db.Khoas.FindAsync(id);
        if (item == null) return NotFound(new { message = "Không tìm thấy khoa." });
        _db.Khoas.Remove(item);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
