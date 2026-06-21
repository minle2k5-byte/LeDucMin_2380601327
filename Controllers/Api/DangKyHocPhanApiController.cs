using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.Data;
using QuanLySinhVien.Models;

namespace QuanLySinhVien.Controllers.Api;

public class DangKyHocPhanDto
{
    public int SinhVienId { get; set; }
    public int LopHocPhanId { get; set; }
    public DateTime NgayDangKy { get; set; } = DateTime.Now;
    public TrangThaiDangKy TrangThai { get; set; } = TrangThaiDangKy.DaDangKy;
}

[Route("api/[controller]")]
[ApiController]
public class DangKyHocPhanApiController : ControllerBase
{
    private readonly AppDbContext _db;
    public DangKyHocPhanApiController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _db.DangKyHocPhans.AsNoTracking()
        .Include(x => x.SinhVien)
        .Include(x => x.LopHocPhan)!.ThenInclude(x => x!.HocPhan)
        .OrderByDescending(x => x.NgayDangKy)
        .Select(x => new
        {
            x.Id,
            x.SinhVienId,
            TenSinhVien = x.SinhVien != null ? x.SinhVien.HoTen : null,
            x.LopHocPhanId,
            TenHocPhan = x.LopHocPhan != null && x.LopHocPhan.HocPhan != null ? x.LopHocPhan.HocPhan.TenHocPhan : null,
            x.NgayDangKy,
            x.TrangThai
        })
        .ToListAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _db.DangKyHocPhans.AsNoTracking()
            .Include(x => x.SinhVien)
            .Include(x => x.LopHocPhan)!.ThenInclude(x => x!.HocPhan)
            .Where(x => x.Id == id)
            .Select(x => new
            {
                x.Id,
                x.SinhVienId,
                TenSinhVien = x.SinhVien != null ? x.SinhVien.HoTen : null,
                x.LopHocPhanId,
                TenHocPhan = x.LopHocPhan != null && x.LopHocPhan.HocPhan != null ? x.LopHocPhan.HocPhan.TenHocPhan : null,
                x.NgayDangKy,
                x.TrangThai
            })
            .FirstOrDefaultAsync();

        return item == null ? NotFound(new { message = "Không tìm thấy đăng ký học phần." }) : Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Create(DangKyHocPhanDto dto)
    {
        if (!await _db.SinhViens.AnyAsync(x => x.Id == dto.SinhVienId && !x.DaXoa))
            return BadRequest(new { message = "Sinh viên không tồn tại." });

        if (!await _db.LopHocPhans.AnyAsync(x => x.Id == dto.LopHocPhanId))
            return BadRequest(new { message = "Lớp học phần không tồn tại." });

        if (await _db.DangKyHocPhans.AnyAsync(x => x.SinhVienId == dto.SinhVienId && x.LopHocPhanId == dto.LopHocPhanId && x.TrangThai == TrangThaiDangKy.DaDangKy))
            return BadRequest(new { message = "Sinh viên đã đăng ký lớp học phần này." });

        var model = new DangKyHocPhan
        {
            SinhVienId = dto.SinhVienId,
            LopHocPhanId = dto.LopHocPhanId,
            NgayDangKy = dto.NgayDangKy,
            TrangThai = dto.TrangThai
        };

        _db.DangKyHocPhans.Add(model);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = model.Id }, new { model.Id, model.SinhVienId, model.LopHocPhanId, model.NgayDangKy, model.TrangThai });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, DangKyHocPhanDto dto)
    {
        var item = await _db.DangKyHocPhans.FindAsync(id);
        if (item == null)
            return NotFound(new { message = "Không tìm thấy đăng ký học phần." });

        if (!await _db.SinhViens.AnyAsync(x => x.Id == dto.SinhVienId && !x.DaXoa))
            return BadRequest(new { message = "Sinh viên không tồn tại." });

        if (!await _db.LopHocPhans.AnyAsync(x => x.Id == dto.LopHocPhanId))
            return BadRequest(new { message = "Lớp học phần không tồn tại." });

        item.SinhVienId = dto.SinhVienId;
        item.LopHocPhanId = dto.LopHocPhanId;
        item.NgayDangKy = dto.NgayDangKy;
        item.TrangThai = dto.TrangThai;

        await _db.SaveChangesAsync();
        return Ok(new { item.Id, item.SinhVienId, item.LopHocPhanId, item.NgayDangKy, item.TrangThai });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _db.DangKyHocPhans.FindAsync(id);
        if (item == null)
            return NotFound(new { message = "Không tìm thấy đăng ký học phần." });

        _db.DangKyHocPhans.Remove(item);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
