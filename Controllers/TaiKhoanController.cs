using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.Data;
using QuanLySinhVien.Models;
using QuanLySinhVien.ViewModels;
using System.Security.Claims;
using QuanLySinhVien.Services;
namespace QuanLySinhVien.Controllers;

public class TaiKhoanController : Controller
{
    private readonly AppDbContext _db;
    private readonly EmailService _emailService;

    public TaiKhoanController(AppDbContext db, EmailService emailService)
    {
        _db = db;
        _emailService = emailService;
    }
    public IActionResult DangNhap()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> DangNhap(DangNhapVM vm)
    {
        if (!ModelState.IsValid)
            return View(vm);

        var user = _db.NguoiDungs.FirstOrDefault(x =>
            x.TenDangNhap == vm.TenDangNhap &&
            x.MatKhau == vm.MatKhau &&
            x.KichHoat);

        if (user == null)
        {
            ModelState.AddModelError("", "Tên đăng nhập hoặc mật khẩu không đúng");
            return View(vm);
        }

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, user.TenDangNhap),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.VaiTro.ToString())
        };

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(
                new ClaimsIdentity(
                    claims,
                    CookieAuthenticationDefaults.AuthenticationScheme)));

        if (user.VaiTro == VaiTro.Admin)
            return RedirectToAction("Index", "Dashboard");

        if (user.VaiTro == VaiTro.GiangVien)
            return RedirectToAction("Index", "ThoiKhoaBieu");

        if (user.VaiTro == VaiTro.SinhVien)
            return RedirectToAction("Index", "DangKyHocPhan");

        return RedirectToAction("DangNhap", "TaiKhoan");
    }

    [Authorize(Roles = "Admin")]
    public IActionResult DanhSach()
    {
        var ds = _db.NguoiDungs.ToList();
        return View(ds);
    }

    [Authorize(Roles = "Admin")]
    public IActionResult DangKy()
    {
        return View();
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public IActionResult DangKy(DangKyVM vm)
    {
        if (!ModelState.IsValid)
            return View(vm);

        if (_db.NguoiDungs.Any(x => x.TenDangNhap == vm.TenDangNhap))
        {
            ModelState.AddModelError("TenDangNhap", "Tên đăng nhập đã tồn tại");
            return View(vm);
        }

        if (_db.NguoiDungs.Any(x => x.Email == vm.Email))
        {
            ModelState.AddModelError("Email", "Email đã tồn tại");
            return View(vm);
        }

        SinhVien? sinhVien = null;
        GiangVien? giangVien = null;

        if (vm.VaiTro == VaiTro.SinhVien)
        {
            if (string.IsNullOrWhiteSpace(vm.MSSV))
            {
                ModelState.AddModelError("MSSV", "Vui lòng nhập MSSV khi tạo tài khoản sinh viên");
                return View(vm);
            }

            sinhVien = _db.SinhViens.FirstOrDefault(x => x.MSSV == vm.MSSV);

            if (sinhVien == null)
            {
                ModelState.AddModelError("MSSV", "Không tìm thấy sinh viên có MSSV này");
                return View(vm);
            }

            if (sinhVien.NguoiDungId != null)
            {
                ModelState.AddModelError("MSSV", "Sinh viên này đã có tài khoản");
                return View(vm);
            }
        }

        if (vm.VaiTro == VaiTro.GiangVien)
        {
            if (string.IsNullOrWhiteSpace(vm.MaGV))
            {
                ModelState.AddModelError("MaGV", "Vui lòng nhập mã giảng viên khi tạo tài khoản giảng viên");
                return View(vm);
            }

            giangVien = _db.GiangViens.FirstOrDefault(x => x.MaGV == vm.MaGV);

            if (giangVien == null)
            {
                ModelState.AddModelError("MaGV", "Không tìm thấy giảng viên");
                return View(vm);
            }

            if (giangVien.NguoiDungId != null)
            {
                ModelState.AddModelError("MaGV", "Giảng viên này đã có tài khoản");
                return View(vm);
            }
        }

        var taiKhoan = new NguoiDung
        {
            TenDangNhap = vm.TenDangNhap,
            MatKhau = vm.MatKhau,
            Email = vm.Email,
            VaiTro = vm.VaiTro,
            KichHoat = true
        };

        _db.NguoiDungs.Add(taiKhoan);
        _db.SaveChanges();

        if (sinhVien != null)
        {
            sinhVien.NguoiDungId = taiKhoan.Id;
            sinhVien.Email = taiKhoan.Email;
        }

        if (giangVien != null)
        {
            giangVien.NguoiDungId = taiKhoan.Id;
            giangVien.Email = taiKhoan.Email;
        }

        _db.AuditLogs.Add(new AuditLog
        {
            NguoiThucHien = User.Identity?.Name ?? "",
            HanhDong = "Tạo tài khoản",
            BangDuLieu = "NguoiDung",
            DuLieuCu = "",
            DuLieuMoi = taiKhoan.TenDangNhap,
            ThoiGian = DateTime.Now
        });

        _db.SaveChanges();

        TempData["ThongBao"] =
            $"Tạo tài khoản thành công! Tên đăng nhập: {taiKhoan.TenDangNhap} - Mật khẩu: {taiKhoan.MatKhau}";

        return RedirectToAction(nameof(DanhSach));
    }

    [Authorize(Roles = "Admin")]
    public IActionResult Sua(int id)
    {
        var item = _db.NguoiDungs.Find(id);

        if (item == null)
            return NotFound();

        return View(item);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public IActionResult Sua(NguoiDung model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var cu = _db.NguoiDungs
            .AsNoTracking()
            .FirstOrDefault(x => x.Id == model.Id);

        var sinhVien = _db.SinhViens
            .FirstOrDefault(x => x.NguoiDungId == model.Id);

        if (sinhVien != null)
        {
            sinhVien.Email = model.Email;
        }

        var giangVien = _db.GiangViens
            .FirstOrDefault(x => x.NguoiDungId == model.Id);

        if (giangVien != null)
        {
            giangVien.Email = model.Email;
        }

        _db.NguoiDungs.Update(model);

        _db.AuditLogs.Add(new AuditLog
        {
            NguoiThucHien = User.Identity?.Name ?? "",
            HanhDong = "Sửa tài khoản",
            BangDuLieu = "NguoiDung",
            DuLieuCu = cu == null ? "" : $"Tên: {cu.TenDangNhap}, Email: {cu.Email}, Vai trò: {cu.VaiTro}",
            DuLieuMoi = $"Tên: {model.TenDangNhap}, Email: {model.Email}, Vai trò: {model.VaiTro}",
            ThoiGian = DateTime.Now
        });

        _db.SaveChanges();

        return RedirectToAction(nameof(DanhSach));
    }

    [Authorize(Roles = "Admin")]
    public IActionResult Xoa(int id)
    {
        var item = _db.NguoiDungs.Find(id);

        if (item != null)
        {
            var sinhVien = _db.SinhViens
                .FirstOrDefault(x => x.NguoiDungId == item.Id);

            if (sinhVien != null)
            {
                sinhVien.NguoiDungId = null;
            }

            var giangVien = _db.GiangViens
                .FirstOrDefault(x => x.NguoiDungId == item.Id);

            if (giangVien != null)
            {
                giangVien.NguoiDungId = null;
            }

            _db.AuditLogs.Add(new AuditLog
            {
                NguoiThucHien = User.Identity?.Name ?? "",
                HanhDong = "Xóa tài khoản",
                BangDuLieu = "NguoiDung",
                DuLieuCu = item.TenDangNhap,
                DuLieuMoi = "",
                ThoiGian = DateTime.Now
            });

            _db.NguoiDungs.Remove(item);
            _db.SaveChanges();
        }

        return RedirectToAction(nameof(DanhSach));
    }

    [Authorize(Roles = "Admin")]
    public IActionResult DoiTrangThai(int id)
    {
        var item = _db.NguoiDungs.Find(id);

        if (item != null)
        {
            item.KichHoat = !item.KichHoat;

            _db.AuditLogs.Add(new AuditLog
            {
                NguoiThucHien = User.Identity?.Name ?? "",
                HanhDong = item.KichHoat
                    ? "Mở khóa tài khoản"
                    : "Khóa tài khoản",
                BangDuLieu = "NguoiDung",
                DuLieuCu = "",
                DuLieuMoi = item.TenDangNhap,
                ThoiGian = DateTime.Now
            });

            _db.SaveChanges();
        }

        return RedirectToAction(nameof(DanhSach));
    }

    [Authorize(Roles = "Admin")]
    public IActionResult ResetMatKhau(int id)
    {
        var item = _db.NguoiDungs.Find(id);

        if (item != null)
        {
            item.MatKhau = "Sv@123";

            _db.AuditLogs.Add(new AuditLog
            {
                NguoiThucHien = User.Identity?.Name ?? "",
                HanhDong = "Reset mật khẩu",
                BangDuLieu = "NguoiDung",
                DuLieuCu = "",
                DuLieuMoi = item.TenDangNhap,
                ThoiGian = DateTime.Now
            });

            _db.SaveChanges();

            TempData["ThongBao"] =
                $"Đã reset mật khẩu tài khoản {item.TenDangNhap} về Sv@123";
        }

        return RedirectToAction(nameof(DanhSach));
    }

    [Authorize]
    public IActionResult DoiMatKhau()
    {
        return View();
    }

    [HttpPost]
    [Authorize]
    public IActionResult DoiMatKhau(
        string matKhauCu,
        string matKhauMoi,
        string xacNhanMatKhau)
    {
        var tenDangNhap = User.Identity?.Name;

        var user = _db.NguoiDungs
            .FirstOrDefault(x => x.TenDangNhap == tenDangNhap);

        if (user == null)
            return RedirectToAction(nameof(DangNhap));

        if (user.MatKhau != matKhauCu)
        {
            ViewBag.Loi = "Mật khẩu cũ không đúng";
            return View();
        }

        if (matKhauMoi != xacNhanMatKhau)
        {
            ViewBag.Loi = "Xác nhận mật khẩu không khớp";
            return View();
        }

        user.MatKhau = matKhauMoi;
        _db.SaveChanges();

        ViewBag.ThanhCong = "Đổi mật khẩu thành công";
        return View();
    }

    public async Task<IActionResult> DangXuat()
    {
        await HttpContext.SignOutAsync();

        return RedirectToAction("DangNhap", "TaiKhoan");
    }

    public IActionResult KhongCoQuyen()
    {
        return View();
    }
    [AllowAnonymous]
    public IActionResult QuenMatKhau()
    {
        return View();
    }


    [HttpPost]
    public IActionResult QuenMatKhau(string email)
    {
        var user = _db.NguoiDungs.FirstOrDefault(x => x.Email == email);

        if (user == null)
        {
            ViewBag.Loi = "Email không tồn tại trong hệ thống.";
            return View();
        }

        var otp = new Random().Next(100000, 999999).ToString();

        HttpContext.Session.SetString("ResetEmail", email);
        HttpContext.Session.SetString("ResetOtp", otp);
        HttpContext.Session.SetString("OtpTime", DateTime.Now.ToString());

        _emailService.SendOtp(email, otp);

        return RedirectToAction(nameof(XacNhanOtp));
    }

    public IActionResult XacNhanOtp()
    {
        return View();
    }

    [HttpPost]
    public IActionResult XacNhanOtp(string otp)
    {
        var sessionOtp = HttpContext.Session.GetString("ResetOtp");
        var otpTimeText = HttpContext.Session.GetString("OtpTime");

        if (sessionOtp == null || otpTimeText == null)
        {
            ViewBag.Loi = "OTP không hợp lệ hoặc đã hết hạn.";
            return View();
        }

        var otpTime = DateTime.Parse(otpTimeText);

        if (DateTime.Now.Subtract(otpTime).TotalMinutes > 5)
        {
            ViewBag.Loi = "OTP đã hết hạn.";
            return View();
        }

        if (otp != sessionOtp)
        {
            ViewBag.Loi = "Mã OTP không đúng.";
            return View();
        }

        HttpContext.Session.SetString("OtpDaXacNhan", "true");

        return RedirectToAction(nameof(DatLaiMatKhau));
    }

    public IActionResult DatLaiMatKhau()
    {
        if (HttpContext.Session.GetString("OtpDaXacNhan") != "true")
            return RedirectToAction(nameof(QuenMatKhau));

        return View();
    }

    [HttpPost]
    public IActionResult DatLaiMatKhau(string matKhauMoi, string xacNhanMatKhau)
    {
        if (matKhauMoi != xacNhanMatKhau)
        {
            ViewBag.Loi = "Xác nhận mật khẩu không khớp.";
            return View();
        }

        var email = HttpContext.Session.GetString("ResetEmail");

        if (email == null)
            return RedirectToAction(nameof(QuenMatKhau));

        var user = _db.NguoiDungs.FirstOrDefault(x => x.Email == email);

        if (user == null)
            return RedirectToAction(nameof(QuenMatKhau));

        user.MatKhau = matKhauMoi;
        _db.SaveChanges();

        HttpContext.Session.Remove("ResetEmail");
        HttpContext.Session.Remove("ResetOtp");
        HttpContext.Session.Remove("OtpTime");
        HttpContext.Session.Remove("OtpDaXacNhan");

        TempData["ThongBao"] = "Đặt lại mật khẩu thành công. Vui lòng đăng nhập.";

        return RedirectToAction(nameof(DangNhap));
    }
}