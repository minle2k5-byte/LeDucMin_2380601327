using System.ComponentModel.DataAnnotations;
using QuanLySinhVien.Models;

namespace QuanLySinhVien.ViewModels;

public class DangKyVM
{
    [Required]
    [Display(Name = "Tên đăng nhập")]
    public string TenDangNhap { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Mật khẩu")]
    public string MatKhau { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Vai trò")]
    public VaiTro VaiTro { get; set; }

    public string? MSSV { get; set; }

    public string? MaGV { get; set; }
}