using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.Data;
using QuanLySinhVien.Models;

namespace QuanLySinhVien.Controllers.Api;

public class HocPhanDto
{
    public string MaHocPhan { get; set; } = string.Empty;
    public string TenHocPhan { get; set; } = string.Empty;
    public int SoTinChi { get; set; }
    public int SoTiet { get; set; }
    public string? DieuKienTienQuyet { get; set; }
}

[Route("api/[controller]")]
[ApiController]
public class HocPhanApiController : ControllerBase
{
    private readonly AppDbContext _db;
    public HocPhanApiController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _db.HocPhans.AsNoTracking().Where(x => !x.DaXoa).OrderBy(x => x.MaHocPhan).Select(x => new { x.Id, x.MaHocPhan, x.TenHocPhan, x.SoTinChi, x.SoTiet, x.DieuKienTienQuyet }).ToListAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _db.HocPhans.AsNoTracking().Where(x => x.Id == id && !x.DaXoa).Select(x => new { x.Id, x.MaHocPhan, x.TenHocPhan, x.SoTinChi, x.SoTiet, x.DieuKienTienQuyet }).FirstOrDefaultAsync();
        return item == null ? NotFound(new { message = "Không tìm thấy học phần." }) : Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Create(HocPhanDto dto)
    {
        var cu = await _db.HocPhans.FirstOrDefaultAsync(x => x.MaHocPhan == dto.MaHocPhan);
        if (cu != null)
        {
            if (!cu.DaXoa) return BadRequest(new { message = "Mã học phần đã tồn tại." });
            cu.TenHocPhan = dto.TenHocPhan; cu.SoTinChi = dto.SoTinChi; cu.SoTiet = dto.SoTiet; cu.DieuKienTienQuyet = dto.DieuKienTienQuyet; cu.DaXoa = false;
            await _db.SaveChangesAsync();
            return Ok(new { cu.Id, cu.MaHocPhan, cu.TenHocPhan });
        }
        var model = new HocPhan { MaHocPhan = dto.MaHocPhan, TenHocPhan = dto.TenHocPhan, SoTinChi = dto.SoTinChi, SoTiet = dto.SoTiet, DieuKienTienQuyet = dto.DieuKienTienQuyet };
        _db.HocPhans.Add(model);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = model.Id }, new { model.Id, model.MaHocPhan, model.TenHocPhan });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, HocPhanDto dto)
    {
        var item = await _db.HocPhans.FindAsync(id);
        if (item == null || item.DaXoa) return NotFound(new { message = "Không tìm thấy học phần." });
        if (await _db.HocPhans.AnyAsync(x => x.Id != id && x.MaHocPhan == dto.MaHocPhan && !x.DaXoa)) return BadRequest(new { message = "Mã học phần đã tồn tại." });
        item.MaHocPhan = dto.MaHocPhan; item.TenHocPhan = dto.TenHocPhan; item.SoTinChi = dto.SoTinChi; item.SoTiet = dto.SoTiet; item.DieuKienTienQuyet = dto.DieuKienTienQuyet;
        await _db.SaveChangesAsync();
        return Ok(new { item.Id, item.MaHocPhan, item.TenHocPhan });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _db.HocPhans.FindAsync(id);
        if (item == null) return NotFound(new { message = "Không tìm thấy học phần." });
        item.DaXoa = true;
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
