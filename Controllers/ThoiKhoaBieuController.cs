using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.Data;
using QuanLySinhVien.Models;

namespace QuanLySinhVien.Controllers;

[Authorize]
public class ThoiKhoaBieuController : Controller
{
    private readonly AppDbContext _db;

    public ThoiKhoaBieuController(AppDbContext db)
    {
        _db = db;
    }

    private void TaoSelectList()
    {
        ViewBag.HocPhanId = new SelectList(
            _db.HocPhans.Where(x => !x.DaXoa).OrderBy(x => x.TenHocPhan).ToList(),
            "Id", "TenHocPhan");

        ViewBag.GiangVienId = new SelectList(
            _db.GiangViens.Where(x => !x.DaXoa).OrderBy(x => x.HoTen).ToList(),
            "Id", "HoTen");

        ViewBag.HocKyId = new SelectList(
            _db.HocKys
                .Include(x => x.NamHoc)
                .Select(x => new
                {
                    x.Id,
                    x.TenHocKy,
                    NamBatDau = x.NamHoc!.NgayBatDau.Year,
                    NamKetThuc = x.NamHoc!.NgayKetThuc.Year,
                    ThuTu = x.TenHocKy.Contains("1") ? 1 : x.TenHocKy.Contains("2") ? 2 : 3
                })
                .OrderBy(x => x.NamBatDau)
                .ThenBy(x => x.ThuTu)
                .Select(x => new
                {
                    x.Id,
                    Ten = x.TenHocKy + " - " + x.NamBatDau + "-" + x.NamKetThuc
                })
                .ToList(),
            "Id", "Ten");
    }

    private static List<LichHoc> LayLichHopLe(LopHocPhan model)
    {
        var lichs = (model.LichHocs ?? new List<LichHoc>())
            .Where(x =>
                !string.IsNullOrWhiteSpace(x.Thu) &&
                x.NgayHoc.HasValue &&
                x.TietBatDau > 0 &&
                x.TietKetThuc >= x.TietBatDau &&
                !string.IsNullOrWhiteSpace(x.PhongHoc))
            .Select(x => new LichHoc
            {
                Thu = x.Thu.Trim(),
                TietBatDau = x.TietBatDau,
                TietKetThuc = x.TietKetThuc,
                PhongHoc = x.PhongHoc.Trim(),
                NgayHoc = x.NgayHoc
            })
            .ToList();

        return lichs;
    }

    private static void DongBoLichDauTien(LopHocPhan model)
    {
        var lich = model.LichHocs.FirstOrDefault();
        if (lich == null) return;

        model.Thu = lich.Thu;
        model.TietBatDau = lich.TietBatDau;
        model.TietKetThuc = lich.TietKetThuc;
        model.PhongHoc = lich.PhongHoc;
        model.NgayHoc = lich.NgayHoc;
    }

    private static void ThemLichCuNeuCan(LopHocPhan item)
    {
        if (!item.LichHocs.Any())
        {
            item.LichHocs.Add(new LichHoc
            {
                LopHocPhanId = item.Id,
                Thu = item.Thu,
                TietBatDau = item.TietBatDau,
                TietKetThuc = item.TietKetThuc,
                PhongHoc = item.PhongHoc,
                NgayHoc = item.NgayHoc
            });
        }
    }

    [Authorize]
    public IActionResult Index()
    {
        var ds = _db.LopHocPhans
            .Include(x => x.HocPhan)
            .Include(x => x.GiangVien)
            .Include(x => x.HocKy)!.ThenInclude(x => x!.NamHoc)
            .Include(x => x.LichHocs)
            .AsQueryable();

        if (User.IsInRole("GiangVien"))
        {
            var tenDangNhap = User.Identity?.Name;
            var giangVien = _db.GiangViens
                .Include(x => x.NguoiDung)
                .FirstOrDefault(x => !x.DaXoa && x.NguoiDung != null && x.NguoiDung.TenDangNhap == tenDangNhap);

            if (giangVien == null)
                return View(new List<LopHocPhan>());

            ds = ds.Where(x => x.GiangVienId == giangVien.Id);
        }

        if (User.IsInRole("SinhVien"))
            return RedirectToAction(nameof(CaNhan));

        var data = ds.ToList();
        foreach (var item in data) ThemLichCuNeuCan(item);

        return View(data.OrderBy(x => x.LichHocs.Min(l => l.NgayHoc) ?? x.NgayHoc).ToList());
    }

    [Authorize(Roles = "Admin")]
    public IActionResult Them()
    {
        TaoSelectList();
        return View(new LopHocPhan
        {
            LichHocs = new List<LichHoc>
            {
                new LichHoc { Thu = "Thứ 2", TietBatDau = 1, TietKetThuc = 3 }
            }
        });
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public IActionResult Them(LopHocPhan model)
    {
        XoaLoiLichHocTrong(model);

        model.LichHocs = LayLichHopLe(model);
        if (BiTrungLich(model.HocKyId, model.LichHocs))
        {
            ModelState.AddModelError("LichHocs", "Lịch học bị trùng phòng, thứ và tiết với môn học khác.");
        }

        if (BiTrungGiangVien(model.HocKyId, model.GiangVienId, model.LichHocs))
        {
            ModelState.AddModelError("LichHocs", "Giảng viên đã có lịch dạy trùng thứ và tiết.");
        }

        if (!model.LichHocs.Any())
            ModelState.AddModelError("LichHocs", "Cần nhập ít nhất 1 buổi học.");

        if (!ModelState.IsValid)
        {
            TaoSelectList();
            return View(model);
        }

        DongBoLichDauTien(model);
        _db.LopHocPhans.Add(model);
        _db.SaveChanges();

        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public IActionResult Sua(int id)
    {
        var item = _db.LopHocPhans
            .Include(x => x.LichHocs)
            .FirstOrDefault(x => x.Id == id);

        if (item == null)
            return NotFound();

        ThemLichCuNeuCan(item);
        TaoSelectList();
        return View(item);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public IActionResult Sua(LopHocPhan model)
    {
        XoaLoiLichHocTrong(model);

        model.LichHocs = LayLichHopLe(model);
        if (BiTrungLich(model.HocKyId, model.LichHocs, model.Id))
        {
            ModelState.AddModelError("LichHocs", "Lịch học bị trùng phòng, thứ và tiết với môn học khác.");
        }

        if (BiTrungGiangVien(model.HocKyId, model.GiangVienId, model.LichHocs, model.Id))
        {
            ModelState.AddModelError("LichHocs", "Giảng viên đã có lịch dạy trùng thứ và tiết.");
        }

        if (!model.LichHocs.Any())
            ModelState.AddModelError("LichHocs", "Cần nhập ít nhất 1 buổi học.");

        if (!ModelState.IsValid)
        {
            TaoSelectList();
            return View(model);
        }
    
    var item = _db.LopHocPhans
            .Include(x => x.LichHocs)
            .FirstOrDefault(x => x.Id == model.Id);

        if (item == null)
            return NotFound();

        item.HocPhanId = model.HocPhanId;
        item.GiangVienId = model.GiangVienId;
        item.HocKyId = model.HocKyId;
        item.SiSoToiDa = model.SiSoToiDa;
        item.NgayMoDangKy = model.NgayMoDangKy;
        item.NgayDongDangKy = model.NgayDongDangKy;

        _db.LichHocs.RemoveRange(item.LichHocs);
        item.LichHocs = model.LichHocs;
        DongBoLichDauTien(item);

        _db.SaveChanges();
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public IActionResult Xoa(int id)
    {
        var item = _db.LopHocPhans.Find(id);
        if (item != null)
        {
            _db.LopHocPhans.Remove(item);
            _db.SaveChanges();
        }
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "SinhVien")]
    public IActionResult CaNhan()
    {
        var tenDangNhap = User.Identity?.Name;
        var sinhVien = _db.SinhViens
            .Include(x => x.NguoiDung)
            .FirstOrDefault(x => !x.DaXoa && x.NguoiDung != null && x.NguoiDung.TenDangNhap == tenDangNhap);

        if (sinhVien == null)
            return View("Index", new List<LopHocPhan>());

        var ds = _db.DangKyHocPhans
            .Include(x => x.LopHocPhan)!.ThenInclude(x => x!.HocPhan)
            .Include(x => x.LopHocPhan)!.ThenInclude(x => x!.GiangVien)
            .Include(x => x.LopHocPhan)!.ThenInclude(x => x!.HocKy)!.ThenInclude(x => x!.NamHoc)
            .Include(x => x.LopHocPhan)!.ThenInclude(x => x!.LichHocs)
            .Where(x => x.SinhVienId == sinhVien.Id && x.TrangThai == TrangThaiDangKy.DaDangKy)
            .Select(x => x.LopHocPhan!)
            .ToList();

        foreach (var item in ds) ThemLichCuNeuCan(item);
        return View("Index", ds);
    }
    private void XoaLoiLichHocTrong(LopHocPhan model)
    {
        for (int i = 0; i < (model.LichHocs?.Count ?? 0); i++)
        {
            var lh = model.LichHocs[i];

            var trong = string.IsNullOrWhiteSpace(lh.Thu)
                       && !lh.NgayHoc.HasValue
                       && lh.TietBatDau == 0
                       && lh.TietKetThuc == 0
                       && string.IsNullOrWhiteSpace(lh.PhongHoc);

            if (trong)
            {
                ModelState.Remove($"LichHocs[{i}].Thu");
                ModelState.Remove($"LichHocs[{i}].NgayHoc");
                ModelState.Remove($"LichHocs[{i}].TietBatDau");
                ModelState.Remove($"LichHocs[{i}].TietKetThuc");
                ModelState.Remove($"LichHocs[{i}].PhongHoc");
            }
        }

    }
    private bool BiTrungLich(int? hocKyId, List<LichHoc> lichs, int? lopHocPhanIdDangSua = null)
    {
        if (hocKyId == null)
            return false;

        var lichTrongDb = _db.LichHocs
            .Include(x => x.LopHocPhan)
            .Where(x => x.LopHocPhan != null &&
                        x.LopHocPhan.HocKyId == hocKyId.Value);

        if (lopHocPhanIdDangSua.HasValue)
            lichTrongDb = lichTrongDb.Where(x => x.LopHocPhanId != lopHocPhanIdDangSua.Value);

        foreach (var lichMoi in lichs)
        {
            bool trung = lichTrongDb.Any(x =>
                x.Thu == lichMoi.Thu &&
                x.PhongHoc == lichMoi.PhongHoc &&
                !(
                    lichMoi.TietKetThuc < x.TietBatDau ||
                    lichMoi.TietBatDau > x.TietKetThuc
                ));

            if (trung)
                return true;
        }

        return false;
    }
    private bool BiTrungGiangVien(int? hocKyId, int? giangVienId, List<LichHoc> lichs, int? lopHocPhanIdDangSua = null)
    {
        if (hocKyId == null || giangVienId == null)
            return false;

        var lichTrongDb = _db.LichHocs
            .Include(x => x.LopHocPhan)
            .Where(x => x.LopHocPhan != null &&
                        x.LopHocPhan.HocKyId == hocKyId.Value &&
                        x.LopHocPhan.GiangVienId == giangVienId.Value);

        if (lopHocPhanIdDangSua.HasValue)
            lichTrongDb = lichTrongDb.Where(x => x.LopHocPhanId != lopHocPhanIdDangSua.Value);

        foreach (var lichMoi in lichs)
        {
            bool trung = lichTrongDb.Any(x =>
                x.Thu == lichMoi.Thu &&
                !(
                    lichMoi.TietKetThuc < x.TietBatDau ||
                    lichMoi.TietBatDau > x.TietKetThuc
                ));

            if (trung)
                return true;
        }

        return false;
    }
}
