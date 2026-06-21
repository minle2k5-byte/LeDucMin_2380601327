using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.Data;
using QuanLySinhVien.Models;

namespace QuanLySinhVien.Controllers.Api;

public class TaiKhoanDto
{
    public string TenDangNhap { get; set; } = string.Empty;
    public string MatKhau { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public VaiTro VaiTro { get; set; }
    public bool KichHoat { get; set; } = true;
}

[Route("api/[controller]")]
[ApiController]
public class TaiKhoanApiController : ControllerBase
{
    private readonly AppDbContext _db;
    public TaiKhoanApiController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _db.NguoiDungs.AsNoTracking().OrderBy(x => x.TenDangNhap).Select(x => new { x.Id, x.TenDangNhap, x.Email, x.VaiTro, x.KichHoat }).ToListAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _db.NguoiDungs.AsNoTracking().Where(x => x.Id == id).Select(x => new { x.Id, x.TenDangNhap, x.Email, x.VaiTro, x.KichHoat }).FirstOrDefaultAsync();
        return item == null ? NotFound(new { message = "Không tìm thấy tài khoản." }) : Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Create(TaiKhoanDto dto)
    {
        if (await _db.NguoiDungs.AnyAsync(x => x.TenDangNhap == dto.TenDangNhap)) return BadRequest(new { message = "Tên đăng nhập đã tồn tại." });
        if (await _db.NguoiDungs.AnyAsync(x => x.Email == dto.Email)) return BadRequest(new { message = "Email đã tồn tại." });
        var model = new NguoiDung { TenDangNhap = dto.TenDangNhap, MatKhau = dto.MatKhau, Email = dto.Email, VaiTro = dto.VaiTro, KichHoat = dto.KichHoat };
        _db.NguoiDungs.Add(model); await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = model.Id }, new { model.Id, model.TenDangNhap, model.Email, model.VaiTro, model.KichHoat });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, TaiKhoanDto dto)
    {
        var item = await _db.NguoiDungs.FindAsync(id);
        if (item == null) return NotFound(new { message = "Không tìm thấy tài khoản." });
        if (await _db.NguoiDungs.AnyAsync(x => x.Id != id && x.TenDangNhap == dto.TenDangNhap)) return BadRequest(new { message = "Tên đăng nhập đã tồn tại." });
        if (await _db.NguoiDungs.AnyAsync(x => x.Id != id && x.Email == dto.Email)) return BadRequest(new { message = "Email đã tồn tại." });
        item.TenDangNhap = dto.TenDangNhap; item.MatKhau = dto.MatKhau; item.Email = dto.Email; item.VaiTro = dto.VaiTro; item.KichHoat = dto.KichHoat;
        await _db.SaveChangesAsync(); return Ok(new { item.Id, item.TenDangNhap, item.Email, item.VaiTro, item.KichHoat });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _db.NguoiDungs.FindAsync(id);
        if (item == null) return NotFound(new { message = "Không tìm thấy tài khoản." });
        _db.NguoiDungs.Remove(item); await _db.SaveChangesAsync(); return NoContent();
    }
}
