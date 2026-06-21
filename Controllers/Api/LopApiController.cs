using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.Data;
using QuanLySinhVien.Models;

namespace QuanLySinhVien.Controllers.Api;

public class LopDto
{
    public string MaLop { get; set; } = string.Empty;
    public string TenLop { get; set; } = string.Empty;
    public string? KhoaHoc { get; set; }
    public int KhoaId { get; set; }
}

[Route("api/[controller]")]
[ApiController]
public class LopApiController : ControllerBase
{
    private readonly AppDbContext _db;
    public LopApiController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _db.Lops.AsNoTracking()
        .Include(x => x.Khoa)
        .Where(x => !x.DaXoa)
        .OrderBy(x => x.MaLop)
        .Select(x => new { x.Id, x.MaLop, x.TenLop, x.KhoaHoc, x.KhoaId, TenKhoa = x.Khoa != null ? x.Khoa.TenKhoa : null })
        .ToListAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _db.Lops.AsNoTracking().Include(x => x.Khoa)
            .Where(x => x.Id == id && !x.DaXoa)
            .Select(x => new { x.Id, x.MaLop, x.TenLop, x.KhoaHoc, x.KhoaId, TenKhoa = x.Khoa != null ? x.Khoa.TenKhoa : null })
            .FirstOrDefaultAsync();
        return item == null ? NotFound(new { message = "Không tìm thấy lớp." }) : Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Create(LopDto dto)
    {
        if (!await _db.Khoas.AnyAsync(x => x.Id == dto.KhoaId)) return BadRequest(new { message = "Khoa không tồn tại." });
        var cu = await _db.Lops.FirstOrDefaultAsync(x => x.MaLop == dto.MaLop);
        if (cu != null)
        {
            if (!cu.DaXoa) return BadRequest(new { message = "Mã lớp đã tồn tại." });
            cu.TenLop = dto.TenLop; cu.KhoaHoc = dto.KhoaHoc; cu.KhoaId = dto.KhoaId; cu.DaXoa = false;
            await _db.SaveChangesAsync();
            return Ok(new { cu.Id, cu.MaLop, cu.TenLop });
        }
        var model = new Lop { MaLop = dto.MaLop, TenLop = dto.TenLop, KhoaHoc = dto.KhoaHoc, KhoaId = dto.KhoaId };
        _db.Lops.Add(model);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = model.Id }, new { model.Id, model.MaLop, model.TenLop });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, LopDto dto)
    {
        var item = await _db.Lops.FindAsync(id);
        if (item == null || item.DaXoa) return NotFound(new { message = "Không tìm thấy lớp." });
        if (await _db.Lops.AnyAsync(x => x.Id != id && x.MaLop == dto.MaLop && !x.DaXoa)) return BadRequest(new { message = "Mã lớp đã tồn tại." });
        item.MaLop = dto.MaLop; item.TenLop = dto.TenLop; item.KhoaHoc = dto.KhoaHoc; item.KhoaId = dto.KhoaId;
        await _db.SaveChangesAsync();
        return Ok(new { item.Id, item.MaLop, item.TenLop });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _db.Lops.FindAsync(id);
        if (item == null) return NotFound(new { message = "Không tìm thấy lớp." });
        item.DaXoa = true;
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
