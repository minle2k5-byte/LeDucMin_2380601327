using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.Data;
using QuanLySinhVien.Models;

namespace QuanLySinhVien.Controllers.Api;

public class HocPhiDto
{
    public int SinhVienId { get; set; }
    public int HocKyId { get; set; }
    public int TongTinChi { get; set; }
    public decimal DonGiaTinChi { get; set; } = 1300000;
    public decimal SoTien { get; set; }
    public bool DaThanhToan { get; set; }
}

[Route("api/[controller]")]
[ApiController]
public class HocPhiApiController : ControllerBase
{
    private readonly AppDbContext _db;
    public HocPhiApiController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _db.HocPhis.AsNoTracking()
        .Include(x => x.SinhVien)
        .Include(x => x.HocKy)!.ThenInclude(x => x!.NamHoc)
        .Select(x => new { x.Id, x.SinhVienId, TenSinhVien = x.SinhVien != null ? x.SinhVien.HoTen : null, x.HocKyId, TenHocKy = x.HocKy != null ? x.HocKy.TenHocKy : null, TenNamHoc = x.HocKy != null && x.HocKy.NamHoc != null ? x.HocKy.NamHoc.TenNamHoc : null, x.TongTinChi, x.DonGiaTinChi, x.SoTien, x.DaThanhToan })
        .ToListAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _db.HocPhis.AsNoTracking()
            .Include(x => x.SinhVien)
            .Include(x => x.HocKy)!.ThenInclude(x => x!.NamHoc)
            .Where(x => x.Id == id)
            .Select(x => new { x.Id, x.SinhVienId, TenSinhVien = x.SinhVien != null ? x.SinhVien.HoTen : null, x.HocKyId, TenHocKy = x.HocKy != null ? x.HocKy.TenHocKy : null, TenNamHoc = x.HocKy != null && x.HocKy.NamHoc != null ? x.HocKy.NamHoc.TenNamHoc : null, x.TongTinChi, x.DonGiaTinChi, x.SoTien, x.DaThanhToan })
            .FirstOrDefaultAsync();

        return item == null ? NotFound(new { message = "Không tìm thấy học phí." }) : Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Create(HocPhiDto dto)
    {
        if (!await _db.SinhViens.AnyAsync(x => x.Id == dto.SinhVienId && !x.DaXoa)) return BadRequest(new { message = "Sinh viên không tồn tại." });
        if (!await _db.HocKys.AnyAsync(x => x.Id == dto.HocKyId)) return BadRequest(new { message = "Học kỳ không tồn tại." });
        var model = new HocPhi { SinhVienId = dto.SinhVienId, HocKyId = dto.HocKyId, TongTinChi = dto.TongTinChi, DonGiaTinChi = dto.DonGiaTinChi, SoTien = dto.SoTien, DaThanhToan = dto.DaThanhToan };
        _db.HocPhis.Add(model);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = model.Id }, new { model.Id, model.SinhVienId, model.HocKyId, model.TongTinChi, model.DonGiaTinChi, model.SoTien, model.DaThanhToan });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, HocPhiDto dto)
    {
        var item = await _db.HocPhis.FindAsync(id);
        if (item == null) return NotFound(new { message = "Không tìm thấy học phí." });
        item.SinhVienId = dto.SinhVienId; item.HocKyId = dto.HocKyId; item.TongTinChi = dto.TongTinChi; item.DonGiaTinChi = dto.DonGiaTinChi; item.SoTien = dto.SoTien; item.DaThanhToan = dto.DaThanhToan;
        await _db.SaveChangesAsync();
        return Ok(new { item.Id, item.SinhVienId, item.HocKyId, item.TongTinChi, item.DonGiaTinChi, item.SoTien, item.DaThanhToan });
    }

    [HttpPost("{id:int}/xac-nhan-thanh-toan")]
    public async Task<IActionResult> XacNhanThanhToan(int id)
    {
        var item = await _db.HocPhis.FindAsync(id);
        if (item == null) return NotFound(new { message = "Không tìm thấy học phí." });
        item.DaThanhToan = true;
        await _db.SaveChangesAsync();
        return Ok(new { item.Id, item.DaThanhToan });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _db.HocPhis.FindAsync(id);
        if (item == null) return NotFound(new { message = "Không tìm thấy học phí." });
        _db.HocPhis.Remove(item);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
