using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.Data;
using QuanLySinhVien.Models;

namespace QuanLySinhVien.Controllers.Api;

public class ChungChiDto
{
    public int SinhVienId { get; set; }
    public string TenChungChi { get; set; } = string.Empty;
    public DateTime NgayNop { get; set; } = DateTime.Now;
    public string TepDinhKem { get; set; } = string.Empty;
    public string TrangThai { get; set; } = "Chờ duyệt";
}

[Route("api/[controller]")]
[ApiController]
public class ChungChiApiController : ControllerBase
{
    private readonly AppDbContext _db;

    public ChungChiApiController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var ds = await _db.ChungChis
            .AsNoTracking()
            .Include(x => x.SinhVien)
            .OrderByDescending(x => x.NgayNop)
            .Select(x => new
            {
                x.Id,
                x.SinhVienId,
                TenSinhVien = x.SinhVien != null ? x.SinhVien.HoTen : null,
                x.TenChungChi,
                x.NgayNop,
                x.TepDinhKem,
                x.TrangThai
            })
            .ToListAsync();

        return Ok(ds);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _db.ChungChis
            .AsNoTracking()
            .Include(x => x.SinhVien)
            .Where(x => x.Id == id)
            .Select(x => new
            {
                x.Id,
                x.SinhVienId,
                TenSinhVien = x.SinhVien != null ? x.SinhVien.HoTen : null,
                x.TenChungChi,
                x.NgayNop,
                x.TepDinhKem,
                x.TrangThai
            })
            .FirstOrDefaultAsync();

        if (item == null)
            return NotFound(new { message = "Không tìm thấy chứng chỉ." });

        return Ok(item);
    }

    [HttpPost]
    public async Task<IActionResult> Create(ChungChiDto dto)
    {
        var sinhVien = await _db.SinhViens.FindAsync(dto.SinhVienId);

        if (sinhVien == null)
            return BadRequest(new { message = "Sinh viên không tồn tại." });

        var model = new ChungChi
        {
            SinhVienId = dto.SinhVienId,
            TenChungChi = dto.TenChungChi,
            NgayNop = dto.NgayNop,
            TepDinhKem = dto.TepDinhKem,
            TrangThai = dto.TrangThai
        };

        _db.ChungChis.Add(model);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = model.Id }, new
        {
            model.Id,
            model.SinhVienId,
            model.TenChungChi,
            model.NgayNop,
            model.TepDinhKem,
            model.TrangThai
        });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, ChungChiDto dto)
    {
        var item = await _db.ChungChis.FindAsync(id);

        if (item == null)
            return NotFound(new { message = "Không tìm thấy chứng chỉ." });

        var sinhVien = await _db.SinhViens.FindAsync(dto.SinhVienId);

        if (sinhVien == null)
            return BadRequest(new { message = "Sinh viên không tồn tại." });

        item.SinhVienId = dto.SinhVienId;
        item.TenChungChi = dto.TenChungChi;
        item.NgayNop = dto.NgayNop;
        item.TepDinhKem = dto.TepDinhKem;
        item.TrangThai = dto.TrangThai;

        await _db.SaveChangesAsync();

        return Ok(new
        {
            item.Id,
            item.SinhVienId,
            item.TenChungChi,
            item.NgayNop,
            item.TepDinhKem,
            item.TrangThai
        });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _db.ChungChis.FindAsync(id);

        if (item == null)
            return NotFound(new { message = "Không tìm thấy chứng chỉ." });

        _db.ChungChis.Remove(item);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}