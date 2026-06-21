using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.Data;
using QuanLySinhVien.Models;

namespace QuanLySinhVien.Controllers.Api;

public class LopHocPhanDto
{
    public int HocPhanId { get; set; }
    public int? GiangVienId { get; set; }
    public int HocKyId { get; set; }
    public string Thu { get; set; } = "Thu 2";
    public int TietBatDau { get; set; } = 1;
    public int TietKetThuc { get; set; } = 3;
    public string? PhongHoc { get; set; }
    public int SiSoToiDa { get; set; } = 50;
    public DateTime? NgayHoc { get; set; }
    public DateTime? NgayMoDangKy { get; set; }
    public DateTime? NgayDongDangKy { get; set; }
}

[Route("api/[controller]")]
[ApiController]
public class LopHocPhanApiController : ControllerBase
{
    private readonly AppDbContext _db;
    public LopHocPhanApiController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _db.LopHocPhans.AsNoTracking()
        .Include(x => x.HocPhan)
        .Include(x => x.GiangVien)
        .Include(x => x.HocKy)!.ThenInclude(x => x!.NamHoc)
        .Select(x => new { x.Id, x.HocPhanId, TenHocPhan = x.HocPhan != null ? x.HocPhan.TenHocPhan : null, x.GiangVienId, TenGiangVien = x.GiangVien != null ? x.GiangVien.HoTen : null, x.HocKyId, TenHocKy = x.HocKy != null ? x.HocKy.TenHocKy : null, TenNamHoc = x.HocKy != null && x.HocKy.NamHoc != null ? x.HocKy.NamHoc.TenNamHoc : null, x.Thu, x.TietBatDau, x.TietKetThuc, x.PhongHoc, x.SiSoToiDa, x.NgayHoc, x.NgayMoDangKy, x.NgayDongDangKy })
        .ToListAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _db.LopHocPhans.AsNoTracking()
            .Include(x => x.HocPhan)
            .Include(x => x.GiangVien)
            .Include(x => x.HocKy)!.ThenInclude(x => x!.NamHoc)
            .Where(x => x.Id == id)
            .Select(x => new { x.Id, x.HocPhanId, TenHocPhan = x.HocPhan != null ? x.HocPhan.TenHocPhan : null, x.GiangVienId, TenGiangVien = x.GiangVien != null ? x.GiangVien.HoTen : null, x.HocKyId, TenHocKy = x.HocKy != null ? x.HocKy.TenHocKy : null, TenNamHoc = x.HocKy != null && x.HocKy.NamHoc != null ? x.HocKy.NamHoc.TenNamHoc : null, x.Thu, x.TietBatDau, x.TietKetThuc, x.PhongHoc, x.SiSoToiDa, x.NgayHoc, x.NgayMoDangKy, x.NgayDongDangKy })
            .FirstOrDefaultAsync();

        return item == null ? NotFound(new { message = "Không tìm thấy lớp học phần." }) : Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Create(LopHocPhanDto dto)
    {
        if (!await _db.HocPhans.AnyAsync(x => x.Id == dto.HocPhanId && !x.DaXoa)) return BadRequest(new { message = "Học phần không tồn tại." });
        if (dto.GiangVienId.HasValue && !await _db.GiangViens.AnyAsync(x => x.Id == dto.GiangVienId.Value && !x.DaXoa)) return BadRequest(new { message = "Giảng viên không tồn tại." });
        if (!await _db.HocKys.AnyAsync(x => x.Id == dto.HocKyId)) return BadRequest(new { message = "Học kỳ không tồn tại." });
        var model = new LopHocPhan { HocPhanId = dto.HocPhanId, GiangVienId = dto.GiangVienId, HocKyId = dto.HocKyId, Thu = dto.Thu, TietBatDau = dto.TietBatDau, TietKetThuc = dto.TietKetThuc, PhongHoc = dto.PhongHoc, SiSoToiDa = dto.SiSoToiDa, NgayHoc = dto.NgayHoc, NgayMoDangKy = dto.NgayMoDangKy, NgayDongDangKy = dto.NgayDongDangKy };
        _db.LopHocPhans.Add(model);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = model.Id }, new { model.Id, model.HocPhanId, model.GiangVienId, model.HocKyId, model.Thu, model.TietBatDau, model.TietKetThuc, model.PhongHoc, model.SiSoToiDa, model.NgayHoc, model.NgayMoDangKy, model.NgayDongDangKy });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, LopHocPhanDto dto)
    {
        var item = await _db.LopHocPhans.FindAsync(id);
        if (item == null) return NotFound(new { message = "Không tìm thấy lớp học phần." });
        item.HocPhanId = dto.HocPhanId; item.GiangVienId = dto.GiangVienId; item.HocKyId = dto.HocKyId; item.Thu = dto.Thu; item.TietBatDau = dto.TietBatDau; item.TietKetThuc = dto.TietKetThuc; item.PhongHoc = dto.PhongHoc; item.SiSoToiDa = dto.SiSoToiDa; item.NgayHoc = dto.NgayHoc; item.NgayMoDangKy = dto.NgayMoDangKy; item.NgayDongDangKy = dto.NgayDongDangKy;
        await _db.SaveChangesAsync();
        return Ok(new { item.Id, item.HocPhanId, item.GiangVienId, item.HocKyId, item.Thu, item.TietBatDau, item.TietKetThuc, item.PhongHoc, item.SiSoToiDa, item.NgayHoc, item.NgayMoDangKy, item.NgayDongDangKy });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _db.LopHocPhans.FindAsync(id);
        if (item == null) return NotFound(new { message = "Không tìm thấy lớp học phần." });
        _db.LopHocPhans.Remove(item);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
