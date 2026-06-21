using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.Data;
using QuanLySinhVien.Models;

namespace QuanLySinhVien.Controllers.Api;

public class SinhVienDto
{
    public string MSSV { get; set; } = string.Empty;
    public string HoTen { get; set; } = string.Empty;
    public DateTime NgaySinh { get; set; } = DateTime.Today.AddYears(-18);
    public GioiTinh GioiTinh { get; set; } = GioiTinh.Nam;
    public string Email { get; set; } = string.Empty;
    public string? SoDienThoai { get; set; }
    public string? DiaChi { get; set; }
    public int? LopId { get; set; }
    public int? KhoaId { get; set; }
    public int? NguoiDungId { get; set; }
}

[Route("api/[controller]")]
[ApiController]
public class SinhVienApiController : ControllerBase
{
    private readonly AppDbContext _db;
    public SinhVienApiController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _db.SinhViens.AsNoTracking()
        .Include(x => x.Lop).Include(x => x.Khoa).Include(x => x.NguoiDung)
        .Where(x => !x.DaXoa)
        .OrderBy(x => x.MSSV)
        .Select(x => new { x.Id, x.MSSV, x.HoTen, x.NgaySinh, x.GioiTinh, x.Email, x.SoDienThoai, x.DiaChi, x.LopId, TenLop = x.Lop != null ? x.Lop.TenLop : null, x.KhoaId, TenKhoa = x.Khoa != null ? x.Khoa.TenKhoa : null, x.NguoiDungId, TenDangNhap = x.NguoiDung != null ? x.NguoiDung.TenDangNhap : null })
        .ToListAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _db.SinhViens.AsNoTracking().Include(x => x.Lop).Include(x => x.Khoa).Include(x => x.NguoiDung)
            .Where(x => x.Id == id && !x.DaXoa)
            .Select(x => new { x.Id, x.MSSV, x.HoTen, x.NgaySinh, x.GioiTinh, x.Email, x.SoDienThoai, x.DiaChi, x.LopId, TenLop = x.Lop != null ? x.Lop.TenLop : null, x.KhoaId, TenKhoa = x.Khoa != null ? x.Khoa.TenKhoa : null, x.NguoiDungId, TenDangNhap = x.NguoiDung != null ? x.NguoiDung.TenDangNhap : null })
            .FirstOrDefaultAsync();
        return item == null ? NotFound(new { message = "Không tìm thấy sinh viên." }) : Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Create(SinhVienDto dto)
    {
        var cu = await _db.SinhViens.FirstOrDefaultAsync(x => x.MSSV == dto.MSSV);
        if (cu != null)
        {
            if (!cu.DaXoa) return BadRequest(new { message = "MSSV đã tồn tại." });
            cu.HoTen = dto.HoTen; cu.NgaySinh = dto.NgaySinh; cu.GioiTinh = dto.GioiTinh; cu.Email = dto.Email; cu.SoDienThoai = dto.SoDienThoai; cu.DiaChi = dto.DiaChi; cu.LopId = dto.LopId; cu.KhoaId = dto.KhoaId; cu.NguoiDungId = dto.NguoiDungId; cu.DaXoa = false;
            await _db.SaveChangesAsync();
            return Ok(new { cu.Id, cu.MSSV, cu.HoTen });
        }
        var model = new SinhVien { MSSV = dto.MSSV, HoTen = dto.HoTen, NgaySinh = dto.NgaySinh, GioiTinh = dto.GioiTinh, Email = dto.Email, SoDienThoai = dto.SoDienThoai, DiaChi = dto.DiaChi, LopId = dto.LopId, KhoaId = dto.KhoaId, NguoiDungId = dto.NguoiDungId, DaXoa = false };
        _db.SinhViens.Add(model);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = model.Id }, new { model.Id, model.MSSV, model.HoTen });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, SinhVienDto dto)
    {
        var item = await _db.SinhViens.FindAsync(id);
        if (item == null || item.DaXoa) return NotFound(new { message = "Không tìm thấy sinh viên." });
        if (await _db.SinhViens.AnyAsync(x => x.Id != id && x.MSSV == dto.MSSV && !x.DaXoa)) return BadRequest(new { message = "MSSV đã tồn tại." });
        item.MSSV = dto.MSSV; item.HoTen = dto.HoTen; item.NgaySinh = dto.NgaySinh; item.GioiTinh = dto.GioiTinh; item.Email = dto.Email; item.SoDienThoai = dto.SoDienThoai; item.DiaChi = dto.DiaChi; item.LopId = dto.LopId; item.KhoaId = dto.KhoaId; item.NguoiDungId = dto.NguoiDungId;
        await _db.SaveChangesAsync();
        return Ok(new { item.Id, item.MSSV, item.HoTen });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _db.SinhViens.FindAsync(id);
        if (item == null) return NotFound(new { message = "Không tìm thấy sinh viên." });
        item.DaXoa = true;
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
