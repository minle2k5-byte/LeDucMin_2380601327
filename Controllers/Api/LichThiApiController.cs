using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.Data;
using QuanLySinhVien.Models;

namespace QuanLySinhVien.Controllers.Api;

public class LichThiDto
{
    public int HocPhanId { get; set; }
    public int GiangVienId { get; set; }
    public DateTime NgayThi { get; set; }
    public string GioThi { get; set; } = string.Empty;
    public string PhongThi { get; set; } = string.Empty;
    public string HinhThucThi { get; set; } = string.Empty;
}

[Route("api/[controller]")]
[ApiController]
public class LichThiApiController : ControllerBase
{
    private readonly AppDbContext _db;
    public LichThiApiController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _db.LichThis.AsNoTracking().Include(x => x.HocPhan).Include(x => x.GiangVien).OrderBy(x => x.NgayThi).Select(x => new { x.Id, x.HocPhanId, TenHocPhan = x.HocPhan != null ? x.HocPhan.TenHocPhan : null, x.GiangVienId, TenGiangVien = x.GiangVien != null ? x.GiangVien.HoTen : null, x.NgayThi, x.GioThi, x.PhongThi, x.HinhThucThi }).ToListAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _db.LichThis.AsNoTracking().Include(x => x.HocPhan).Include(x => x.GiangVien).Where(x => x.Id == id).Select(x => new { x.Id, x.HocPhanId, TenHocPhan = x.HocPhan != null ? x.HocPhan.TenHocPhan : null, x.GiangVienId, TenGiangVien = x.GiangVien != null ? x.GiangVien.HoTen : null, x.NgayThi, x.GioThi, x.PhongThi, x.HinhThucThi }).FirstOrDefaultAsync();
        return item == null ? NotFound(new { message = "Không tìm thấy lịch thi." }) : Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Create(LichThiDto dto)
    {
        if (!await _db.HocPhans.AnyAsync(x => x.Id == dto.HocPhanId && !x.DaXoa)) return BadRequest(new { message = "Học phần không tồn tại." });
        if (!await _db.GiangViens.AnyAsync(x => x.Id == dto.GiangVienId && !x.DaXoa)) return BadRequest(new { message = "Giảng viên không tồn tại." });
        var model = new LichThi { HocPhanId = dto.HocPhanId, GiangVienId = dto.GiangVienId, NgayThi = dto.NgayThi, GioThi = dto.GioThi, PhongThi = dto.PhongThi, HinhThucThi = dto.HinhThucThi };
        _db.LichThis.Add(model); await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = model.Id }, new { model.Id, model.HocPhanId, model.GiangVienId, model.NgayThi, model.GioThi, model.PhongThi, model.HinhThucThi });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, LichThiDto dto)
    {
        var item = await _db.LichThis.FindAsync(id);
        if (item == null) return NotFound(new { message = "Không tìm thấy lịch thi." });
        item.HocPhanId = dto.HocPhanId; item.GiangVienId = dto.GiangVienId; item.NgayThi = dto.NgayThi; item.GioThi = dto.GioThi; item.PhongThi = dto.PhongThi; item.HinhThucThi = dto.HinhThucThi;
        await _db.SaveChangesAsync(); return Ok(new { item.Id, item.HocPhanId, item.GiangVienId, item.NgayThi, item.GioThi, item.PhongThi, item.HinhThucThi });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _db.LichThis.FindAsync(id);
        if (item == null) return NotFound(new { message = "Không tìm thấy lịch thi." });
        _db.LichThis.Remove(item); await _db.SaveChangesAsync(); return NoContent();
    }
}
