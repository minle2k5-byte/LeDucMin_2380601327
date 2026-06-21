using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.Data;
using QuanLySinhVien.Models;

namespace QuanLySinhVien.Controllers.Api;

public class ChuyenCanDto
{
    public int SinhVienId { get; set; }
    public int LopHocPhanId { get; set; }
    public DateTime NgayDiemDanh { get; set; } = DateTime.Today;
    public TrangThaiDiemDanh TrangThai { get; set; } = TrangThaiDiemDanh.CoMat;
    public string? GhiChu { get; set; }
}

[Route("api/[controller]")]
[ApiController]
public class ChuyenCanApiController : ControllerBase
{
    private readonly AppDbContext _db;
    public ChuyenCanApiController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var ds = await _db.ChuyenCans.AsNoTracking()
            .Include(x => x.SinhVien)
            .Include(x => x.LopHocPhan)!.ThenInclude(x => x!.HocPhan)
            .OrderByDescending(x => x.NgayDiemDanh)
            .Select(x => new
            {
                x.Id,
                x.SinhVienId,
                TenSinhVien = x.SinhVien != null ? x.SinhVien.HoTen : null,
                x.LopHocPhanId,
                TenHocPhan = x.LopHocPhan != null && x.LopHocPhan.HocPhan != null ? x.LopHocPhan.HocPhan.TenHocPhan : null,
                x.NgayDiemDanh,
                x.TrangThai,
                x.GhiChu
            })
            .ToListAsync();

        return Ok(ds);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _db.ChuyenCans.AsNoTracking()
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
                x.NgayDiemDanh,
                x.TrangThai,
                x.GhiChu
            })
            .FirstOrDefaultAsync();

        return item == null ? NotFound(new { message = "Không tìm thấy chuyên cần." }) : Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Create(ChuyenCanDto dto)
    {
        if (!await _db.SinhViens.AnyAsync(x => x.Id == dto.SinhVienId && !x.DaXoa))
            return BadRequest(new { message = "Sinh viên không tồn tại." });

        if (!await _db.LopHocPhans.AnyAsync(x => x.Id == dto.LopHocPhanId))
            return BadRequest(new { message = "Lớp học phần không tồn tại." });

        var daDangKy = await _db.DangKyHocPhans.AnyAsync(x =>
            x.SinhVienId == dto.SinhVienId &&
            x.LopHocPhanId == dto.LopHocPhanId &&
            x.TrangThai == TrangThaiDangKy.DaDangKy);

        if (!daDangKy)
            return BadRequest(new { message = "Sinh viên chưa đăng ký lớp học phần này." });

        var cu = await _db.ChuyenCans.FirstOrDefaultAsync(x =>
            x.SinhVienId == dto.SinhVienId &&
            x.LopHocPhanId == dto.LopHocPhanId &&
            x.NgayDiemDanh.Date == dto.NgayDiemDanh.Date);

        if (cu != null)
            return BadRequest(new { message = "Đã có điểm danh cho sinh viên này trong ngày. Dùng PUT để cập nhật." });

        var model = new ChuyenCan
        {
            SinhVienId = dto.SinhVienId,
            LopHocPhanId = dto.LopHocPhanId,
            NgayDiemDanh = dto.NgayDiemDanh,
            TrangThai = dto.TrangThai,
            GhiChu = dto.GhiChu
        };

        _db.ChuyenCans.Add(model);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = model.Id }, new { model.Id, model.SinhVienId, model.LopHocPhanId, model.NgayDiemDanh, model.TrangThai, model.GhiChu });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, ChuyenCanDto dto)
    {
        var item = await _db.ChuyenCans.FindAsync(id);
        if (item == null)
            return NotFound(new { message = "Không tìm thấy chuyên cần." });

        if (!await _db.SinhViens.AnyAsync(x => x.Id == dto.SinhVienId && !x.DaXoa))
            return BadRequest(new { message = "Sinh viên không tồn tại." });

        if (!await _db.LopHocPhans.AnyAsync(x => x.Id == dto.LopHocPhanId))
            return BadRequest(new { message = "Lớp học phần không tồn tại." });

        item.SinhVienId = dto.SinhVienId;
        item.LopHocPhanId = dto.LopHocPhanId;
        item.NgayDiemDanh = dto.NgayDiemDanh;
        item.TrangThai = dto.TrangThai;
        item.GhiChu = dto.GhiChu;

        await _db.SaveChangesAsync();
        return Ok(new { item.Id, item.SinhVienId, item.LopHocPhanId, item.NgayDiemDanh, item.TrangThai, item.GhiChu });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _db.ChuyenCans.FindAsync(id);
        if (item == null)
            return NotFound(new { message = "Không tìm thấy chuyên cần." });

        _db.ChuyenCans.Remove(item);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
