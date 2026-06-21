using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.Data;
using QuanLySinhVien.Models;

namespace QuanLySinhVien.Controllers.Api;

public class DiemDto
{
    public int SinhVienId { get; set; }
    public int LopHocPhanId { get; set; }
    public double DiemChuyenCan { get; set; }
    public double DiemGiuaKy { get; set; }
    public double DiemBaiTapCaNhan { get; set; }
    public double DiemCuoiKy { get; set; }
}

[Route("api/[controller]")]
[ApiController]
public class DiemApiController : ControllerBase
{
    private readonly AppDbContext _db;
    public DiemApiController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _db.Diems.AsNoTracking()
        .Include(x => x.SinhVien)
        .Include(x => x.LopHocPhan)!.ThenInclude(x => x!.HocPhan)
        .Include(x => x.LopHocPhan)!.ThenInclude(x => x!.HocKy)!.ThenInclude(x => x!.NamHoc)
        .OrderBy(x => x.SinhVien!.HoTen)
        .Select(x => new
        {
            x.Id,
            x.SinhVienId,
            TenSinhVien = x.SinhVien != null ? x.SinhVien.HoTen : null,
            x.LopHocPhanId,
            TenHocPhan = x.LopHocPhan != null && x.LopHocPhan.HocPhan != null ? x.LopHocPhan.HocPhan.TenHocPhan : null,
            TenHocKy = x.LopHocPhan != null && x.LopHocPhan.HocKy != null ? x.LopHocPhan.HocKy.TenHocKy : null,
            TenNamHoc = x.LopHocPhan != null && x.LopHocPhan.HocKy != null && x.LopHocPhan.HocKy.NamHoc != null ? x.LopHocPhan.HocKy.NamHoc.TenNamHoc : null,
            x.DiemChuyenCan,
            x.DiemGiuaKy,
            x.DiemBaiTapCaNhan,
            x.DiemCuoiKy,
            x.DiemQuaTrinh,
            x.DiemTongKet
        })
        .ToListAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _db.Diems.AsNoTracking()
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
                x.DiemChuyenCan,
                x.DiemGiuaKy,
                x.DiemBaiTapCaNhan,
                x.DiemCuoiKy,
                x.DiemQuaTrinh,
                x.DiemTongKet
            })
            .FirstOrDefaultAsync();

        return item == null ? NotFound(new { message = "Không tìm thấy điểm." }) : Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Create(DiemDto dto)
    {
        if (!await _db.DangKyHocPhans.AnyAsync(x => x.SinhVienId == dto.SinhVienId && x.LopHocPhanId == dto.LopHocPhanId && x.TrangThai == TrangThaiDangKy.DaDangKy))
            return BadRequest(new { message = "Sinh viên chưa đăng ký lớp học phần này." });

        if (await _db.Diems.AnyAsync(x => x.SinhVienId == dto.SinhVienId && x.LopHocPhanId == dto.LopHocPhanId))
            return BadRequest(new { message = "Điểm đã tồn tại. Dùng PUT để cập nhật." });

        var model = new Diem
        {
            SinhVienId = dto.SinhVienId,
            LopHocPhanId = dto.LopHocPhanId,
            DiemChuyenCan = dto.DiemChuyenCan,
            DiemGiuaKy = dto.DiemGiuaKy,
            DiemBaiTapCaNhan = dto.DiemBaiTapCaNhan,
            DiemCuoiKy = dto.DiemCuoiKy
        };

        _db.Diems.Add(model);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = model.Id }, new { model.Id, model.SinhVienId, model.LopHocPhanId, model.DiemChuyenCan, model.DiemGiuaKy, model.DiemBaiTapCaNhan, model.DiemCuoiKy, model.DiemQuaTrinh, model.DiemTongKet });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, DiemDto dto)
    {
        var item = await _db.Diems.FindAsync(id);
        if (item == null)
            return NotFound(new { message = "Không tìm thấy điểm." });

        if (!await _db.DangKyHocPhans.AnyAsync(x => x.SinhVienId == dto.SinhVienId && x.LopHocPhanId == dto.LopHocPhanId && x.TrangThai == TrangThaiDangKy.DaDangKy))
            return BadRequest(new { message = "Sinh viên chưa đăng ký lớp học phần này." });

        item.SinhVienId = dto.SinhVienId;
        item.LopHocPhanId = dto.LopHocPhanId;
        item.DiemChuyenCan = dto.DiemChuyenCan;
        item.DiemGiuaKy = dto.DiemGiuaKy;
        item.DiemBaiTapCaNhan = dto.DiemBaiTapCaNhan;
        item.DiemCuoiKy = dto.DiemCuoiKy;

        await _db.SaveChangesAsync();
        return Ok(new { item.Id, item.SinhVienId, item.LopHocPhanId, item.DiemChuyenCan, item.DiemGiuaKy, item.DiemBaiTapCaNhan, item.DiemCuoiKy, item.DiemQuaTrinh, item.DiemTongKet });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _db.Diems.FindAsync(id);
        if (item == null)
            return NotFound(new { message = "Không tìm thấy điểm." });

        _db.Diems.Remove(item);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
