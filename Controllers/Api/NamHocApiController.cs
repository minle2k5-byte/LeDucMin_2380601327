using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.Data;
using QuanLySinhVien.Models;

namespace QuanLySinhVien.Controllers.Api;

public class NamHocDto
{
    public DateTime NgayBatDau { get; set; }
    public DateTime NgayKetThuc { get; set; }
    public bool DangMo { get; set; } = true;
}

[Route("api/[controller]")]
[ApiController]
public class NamHocApiController : ControllerBase
{
    private readonly AppDbContext _db;
    public NamHocApiController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _db.NamHocs.AsNoTracking().OrderByDescending(x => x.NgayBatDau).Select(x => new { x.Id, x.TenNamHoc, x.NgayBatDau, x.NgayKetThuc, x.DangMo }).ToListAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _db.NamHocs.AsNoTracking().Where(x => x.Id == id).Select(x => new { x.Id, x.TenNamHoc, x.NgayBatDau, x.NgayKetThuc, x.DangMo }).FirstOrDefaultAsync();
        return item == null ? NotFound(new { message = "Không tìm thấy năm học." }) : Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Create(NamHocDto dto)
    {
        if (dto.NgayKetThuc <= dto.NgayBatDau) return BadRequest(new { message = "Ngày kết thúc phải sau ngày bắt đầu." });
        var model = new NamHoc { NgayBatDau = dto.NgayBatDau, NgayKetThuc = dto.NgayKetThuc, DangMo = dto.DangMo };
        _db.NamHocs.Add(model); await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = model.Id }, new { model.Id, model.TenNamHoc, model.NgayBatDau, model.NgayKetThuc, model.DangMo });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, NamHocDto dto)
    {
        var item = await _db.NamHocs.FindAsync(id);
        if (item == null) return NotFound(new { message = "Không tìm thấy năm học." });
        if (dto.NgayKetThuc <= dto.NgayBatDau) return BadRequest(new { message = "Ngày kết thúc phải sau ngày bắt đầu." });
        item.NgayBatDau = dto.NgayBatDau; item.NgayKetThuc = dto.NgayKetThuc; item.DangMo = dto.DangMo;
        await _db.SaveChangesAsync(); return Ok(new { item.Id, item.TenNamHoc, item.NgayBatDau, item.NgayKetThuc, item.DangMo });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _db.NamHocs.FindAsync(id);
        if (item == null) return NotFound(new { message = "Không tìm thấy năm học." });
        _db.NamHocs.Remove(item); await _db.SaveChangesAsync(); return NoContent();
    }
}
