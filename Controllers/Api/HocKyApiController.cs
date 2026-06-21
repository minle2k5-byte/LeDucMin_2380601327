using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.Data;
using QuanLySinhVien.Models;

namespace QuanLySinhVien.Controllers.Api;

public class HocKyDto
{
    public string TenHocKy { get; set; } = string.Empty;
    public int NamHocId { get; set; }
    public bool DangMoDangKy { get; set; }
}

[Route("api/[controller]")]
[ApiController]
public class HocKyApiController : ControllerBase
{
    private readonly AppDbContext _db;
    public HocKyApiController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _db.HocKys.AsNoTracking().Include(x => x.NamHoc).Select(x => new { x.Id, x.TenHocKy, x.NamHocId, TenNamHoc = x.NamHoc != null ? x.NamHoc.TenNamHoc : null, x.DangMoDangKy }).ToListAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _db.HocKys.AsNoTracking().Include(x => x.NamHoc).Where(x => x.Id == id).Select(x => new { x.Id, x.TenHocKy, x.NamHocId, TenNamHoc = x.NamHoc != null ? x.NamHoc.TenNamHoc : null, x.DangMoDangKy }).FirstOrDefaultAsync();
        return item == null ? NotFound(new { message = "Không tìm thấy học kỳ." }) : Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Create(HocKyDto dto)
    {
        if (!await _db.NamHocs.AnyAsync(x => x.Id == dto.NamHocId)) return BadRequest(new { message = "Năm học không tồn tại." });
        var model = new HocKy { TenHocKy = dto.TenHocKy, NamHocId = dto.NamHocId, DangMoDangKy = dto.DangMoDangKy };
        _db.HocKys.Add(model); await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = model.Id }, new { model.Id, model.TenHocKy, model.NamHocId, model.DangMoDangKy });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, HocKyDto dto)
    {
        var item = await _db.HocKys.FindAsync(id);
        if (item == null) return NotFound(new { message = "Không tìm thấy học kỳ." });
        item.TenHocKy = dto.TenHocKy; item.NamHocId = dto.NamHocId; item.DangMoDangKy = dto.DangMoDangKy;
        await _db.SaveChangesAsync(); return Ok(new { item.Id, item.TenHocKy, item.NamHocId, item.DangMoDangKy });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _db.HocKys.FindAsync(id);
        if (item == null) return NotFound(new { message = "Không tìm thấy học kỳ." });
        _db.HocKys.Remove(item); await _db.SaveChangesAsync(); return NoContent();
    }
}
