using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.Data;
using QuanLySinhVien.Models;
using ClosedXML.Excel;

namespace QuanLySinhVien.Controllers;

[Authorize(Roles = "Admin")]
public class SinhVienController : Controller
{
    private readonly AppDbContext _db;

    public SinhVienController(AppDbContext db)
    {
        _db = db;
    }

    void TaoSelectList(int? lopDangChon = null)
    {
        ViewBag.KhoaId = new SelectList(_db.Khoas.ToList(), "Id", "TenKhoa");

        ViewBag.LopId = new SelectList(
            _db.Lops.Include(x => x.Khoa).Where(x => !x.DaXoa).ToList(),
            "Id",
            "TenLop",
            lopDangChon);

        ViewBag.NguoiDungId = new SelectList(
            _db.NguoiDungs.Where(x => x.VaiTro == VaiTro.SinhVien).ToList(),
            "Id",
            "TenDangNhap");

        ViewBag.DanhSachLop = _db.Lops.Where(x => !x.DaXoa).ToList();
    }

    public IActionResult Index(string? tuKhoa)
    {
        var q = _db.SinhViens
            .Include(x => x.Lop)
            .ThenInclude(x => x!.Khoa)
            .Where(x => !x.DaXoa)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(tuKhoa))
        {
            q = q.Where(x =>
                x.MSSV.Contains(tuKhoa) ||
                x.HoTen.Contains(tuKhoa) ||
                x.Email.Contains(tuKhoa) ||
                (x.Lop != null && x.Lop.TenLop.Contains(tuKhoa)) ||
                (x.Lop != null && x.Lop.Khoa != null && x.Lop.Khoa.TenKhoa.Contains(tuKhoa)));
        }

        ViewBag.TuKhoa = tuKhoa;
        return View(q.ToList());
    }

    [Authorize(Roles = "Admin")]
    public IActionResult Them()
    {
        TaoSelectList();
        return View(new SinhVien());
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public IActionResult Them(SinhVien model)
    {
        if (!ModelState.IsValid)
        {
            TaoSelectList(model.LopId);
            return View(model);
        }

        model.DaXoa = false;
        _db.SinhViens.Add(model);
        _db.SaveChanges();

        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public IActionResult Sua(int id)
    {
        var item = _db.SinhViens
            .Include(x => x.Lop)
            .ThenInclude(x => x!.Khoa)
            .FirstOrDefault(x => x.Id == id && !x.DaXoa);

        if (item == null)
            return NotFound();

        TaoSelectList(item.LopId);
        ViewBag.KhoaDangChon = item.Lop?.KhoaId;

        return View(item);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public IActionResult Sua(SinhVien model)
    {
        if (!ModelState.IsValid)
        {
            TaoSelectList(model.LopId);
            return View(model);
        }

        var item = _db.SinhViens.FirstOrDefault(x => x.Id == model.Id && !x.DaXoa);
        if (item == null)
            return NotFound();

        item.MSSV = model.MSSV;
        item.HoTen = model.HoTen;
        item.NgaySinh = model.NgaySinh;
        item.GioiTinh = model.GioiTinh;
        item.Email = model.Email;
        item.SoDienThoai = model.SoDienThoai;
        item.DiaChi = model.DiaChi;
        item.LopId = model.LopId;
        item.KhoaId = model.KhoaId;
        item.NguoiDungId = model.NguoiDungId;

        _db.SaveChanges();
        return RedirectToAction(nameof(Index));
    }

    public IActionResult ChiTiet(int id)
    {
        var item = _db.SinhViens
            .Include(x => x.Lop)
            .ThenInclude(x => x!.Khoa)
            .FirstOrDefault(x => x.Id == id && !x.DaXoa);

        return item == null ? NotFound() : View(item);
    }

    [Authorize(Roles = "Admin")]
    public IActionResult Xoa(int id)
    {
        var item = _db.SinhViens.FirstOrDefault(x => x.Id == id && !x.DaXoa);
        if (item == null)
            return NotFound();

        item.DaXoa = true;
        _db.SaveChanges();

        TempData["ThongBao"] = "Đã ẩn sinh viên thành công.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public IActionResult XuatExcel()
    {
        var ds = _db.SinhViens
            .Include(x => x.Lop)
            .ThenInclude(x => x!.Khoa)
            .Where(x => !x.DaXoa)
            .ToList();

        using var workbook = new XLWorkbook();
        var ws = workbook.Worksheets.Add("SinhVien");

        ws.Cell(1, 1).Value = "MSSV";
        ws.Cell(1, 2).Value = "Họ tên";
        ws.Cell(1, 3).Value = "Ngày sinh";
        ws.Cell(1, 4).Value = "Giới tính";
        ws.Cell(1, 5).Value = "Email";
        ws.Cell(1, 6).Value = "Lớp";
        ws.Cell(1, 7).Value = "Khoa";

        int row = 2;

        foreach (var item in ds)
        {
            ws.Cell(row, 1).Value = item.MSSV;
            ws.Cell(row, 2).Value = item.HoTen;
            ws.Cell(row, 3).Value = item.NgaySinh.ToString("dd/MM/yyyy");
            ws.Cell(row, 4).Value = item.GioiTinh == GioiTinh.Nu ? "Nữ" : "Nam";
            ws.Cell(row, 5).Value = item.Email;
            ws.Cell(row, 6).Value = item.Lop?.TenLop;
            ws.Cell(row, 7).Value = item.Lop?.Khoa?.TenKhoa;
            row++;
        }

        ws.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);

        return File(
            stream.ToArray(),
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            "DanhSachSinhVien.xlsx");
    }
}
