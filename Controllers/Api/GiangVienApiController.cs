using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.Data;
using QuanLySinhVien.Models;

namespace QuanLySinhVien.Controllers.Api;

public class GiangVienDto
{
    public string MaGV { get; set; } = string.Empty;
    public string HoTen { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? ChuyenNganh { get; set; }
    public int? KhoaId { get; set; }
    public int? NguoiDungId { get; set; }
}

[Route("api/[controller]")]
[ApiController]
public class GiangVienApiController : ControllerBase
{
    private readonly AppDbContext _db;
    public GiangVienApiController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _db.GiangViens.AsNoTracking()
        .Include(x => x.Khoa).Include(x => x.NguoiDung)
        .Where(x => !x.DaXoa)
        .OrderBy(x => x.MaGV)
        .Select(x => new { x.Id, x.MaGV, x.HoTen, x.Email, x.ChuyenNganh, x.KhoaId, TenKhoa = x.Khoa != null ? x.Khoa.TenKhoa : null, x.NguoiDungId, TenDangNhap = x.NguoiDung != null ? x.NguoiDung.TenDangNhap : null })
        .ToListAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _db.GiangViens.AsNoTracking().Include(x => x.Khoa).Include(x => x.NguoiDung)
            .Where(x => x.Id == id && !x.DaXoa)
            .Select(x => new { x.Id, x.MaGV, x.HoTen, x.Email, x.ChuyenNganh, x.KhoaId, TenKhoa = x.Khoa != null ? x.Khoa.TenKhoa : null, x.NguoiDungId, TenDangNhap = x.NguoiDung != null ? x.NguoiDung.TenDangNhap : null })
            .FirstOrDefaultAsync();
        return item == null ? NotFound(new { message = "Không tìm thấy giảng viên." }) : Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Create(GiangVienDto dto)
    {
        var cu = await _db.GiangViens.FirstOrDefaultAsync(x => x.MaGV == dto.MaGV);
        if (cu != null)
        {
            if (!cu.DaXoa) return BadRequest(new { message = "Mã giảng viên đã tồn tại." });
            cu.HoTen = dto.HoTen; cu.Email = dto.Email; cu.ChuyenNganh = dto.ChuyenNganh; cu.KhoaId = dto.KhoaId; cu.NguoiDungId = dto.NguoiDungId; cu.DaXoa = false;
            await _db.SaveChangesAsync();
            return Ok(new { cu.Id, cu.MaGV, cu.HoTen });
        }
        var model = new GiangVien { MaGV = dto.MaGV, HoTen = dto.HoTen, Email = dto.Email, ChuyenNganh = dto.ChuyenNganh, KhoaId = dto.KhoaId, NguoiDungId = dto.NguoiDungId };
        _db.GiangViens.Add(model);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = model.Id }, new { model.Id, model.MaGV, model.HoTen });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, GiangVienDto dto)
    {
        var item = await _db.GiangViens.FindAsync(id);
        if (item == null || item.DaXoa) return NotFound(new { message = "Không tìm thấy giảng viên." });
        if (await _db.GiangViens.AnyAsync(x => x.Id != id && x.MaGV == dto.MaGV && !x.DaXoa)) return BadRequest(new { message = "Mã giảng viên đã tồn tại." });
        item.MaGV = dto.MaGV; item.HoTen = dto.HoTen; item.Email = dto.Email; item.ChuyenNganh = dto.ChuyenNganh; item.KhoaId = dto.KhoaId; item.NguoiDungId = dto.NguoiDungId;
        await _db.SaveChangesAsync();
        return Ok(new { item.Id, item.MaGV, item.HoTen });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _db.GiangViens.FindAsync(id);
        if (item == null) return NotFound(new { message = "Không tìm thấy giảng viên." });
        item.DaXoa = true;
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
