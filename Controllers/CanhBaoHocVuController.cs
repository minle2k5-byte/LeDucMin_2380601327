using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.Data;
using QuanLySinhVien.Models;

namespace QuanLySinhVien.Controllers;

[Authorize]
public class CanhBaoHocVuController : Controller
{
    private readonly AppDbContext _db;

    public CanhBaoHocVuController(AppDbContext db)
    {
        _db = db;
    }

    public IActionResult Index()
    {
        var ds = _db.Diems
            .Include(x => x.SinhVien)
                .ThenInclude(x => x!.Lop)
            .Include(x => x.LopHocPhan)
                .ThenInclude(x => x!.HocPhan)
            .AsQueryable();

        if (User.IsInRole("SinhVien"))
        {
            var tenDangNhap = User.Identity?.Name;

            var sinhVien = _db.SinhViens
                .Include(x => x.NguoiDung)
                .FirstOrDefault(x =>
                    x.NguoiDung != null &&
                    x.NguoiDung.TenDangNhap == tenDangNhap);

            if (sinhVien == null)
                return View(new List<Diem>());

            ds = ds.Where(x => x.SinhVienId == sinhVien.Id);
        }

        if (User.IsInRole("GiangVien"))
        {
            var tenDangNhap = User.Identity?.Name;

            var giangVien = _db.GiangViens
                .Include(x => x.NguoiDung)
                .FirstOrDefault(x =>
                    x.NguoiDung != null &&
                    x.NguoiDung.TenDangNhap == tenDangNhap);

            if (giangVien == null)
                return View(new List<Diem>());

            ds = ds.Where(x =>
                x.LopHocPhan != null &&
                x.LopHocPhan.GiangVienId == giangVien.Id);
        }

        var ketQua = ds
            .ToList()
            .Where(x => x.DiemTongKet < 5)
            .ToList();

        return View(ketQua);
    }

    [Authorize(Roles = "Admin,GiangVien")]
    public IActionResult XuatExcel()
    {
        var ds = _db.Diems
            .Include(x => x.SinhVien)
                .ThenInclude(x => x!.Lop)
            .Include(x => x.LopHocPhan)
                .ThenInclude(x => x!.HocPhan)
            .AsQueryable();

        if (User.IsInRole("GiangVien"))
        {
            var tenDangNhap = User.Identity?.Name;

            var giangVien = _db.GiangViens
                .Include(x => x.NguoiDung)
                .FirstOrDefault(x =>
                    x.NguoiDung != null &&
                    x.NguoiDung.TenDangNhap == tenDangNhap);

            if (giangVien == null)
                return RedirectToAction(nameof(Index));

            ds = ds.Where(x =>
                x.LopHocPhan != null &&
                x.LopHocPhan.GiangVienId == giangVien.Id);
        }

        var ketQua = ds
            .ToList()
            .Where(x => x.DiemTongKet < 5)
            .ToList();

        using var workbook = new XLWorkbook();
        var ws = workbook.Worksheets.Add("CanhBaoHocVu");

        ws.Cell(1, 1).Value = "MSSV";
        ws.Cell(1, 2).Value = "Họ tên";
        ws.Cell(1, 3).Value = "Lớp";
        ws.Cell(1, 4).Value = "Học phần";
        ws.Cell(1, 5).Value = "Điểm tổng kết";
        ws.Cell(1, 6).Value = "Cảnh báo";

        int row = 2;

        foreach (var item in ketQua)
        {
            ws.Cell(row, 1).Value = item.SinhVien?.MSSV;
            ws.Cell(row, 2).Value = item.SinhVien?.HoTen;
            ws.Cell(row, 3).Value = item.SinhVien?.Lop?.TenLop;
            ws.Cell(row, 4).Value = item.LopHocPhan?.HocPhan?.TenHocPhan;
            ws.Cell(row, 5).Value = item.DiemTongKet;
            ws.Cell(row, 6).Value = "Điểm thấp, cần cải thiện";
            row++;
        }

        ws.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);

        return File(
            stream.ToArray(),
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            "CanhBaoHocVu.xlsx"
        );
    }
}