using System.ComponentModel.DataAnnotations;
namespace QuanLySinhVien.Models;

public class NguoiDung
{
    public int Id { get; set; }
    [Required, Display(Name="Tên đăng nhập")]
    public string TenDangNhap { get; set; } = string.Empty;
    [Required, Display(Name="Mật khẩu")]
    public string MatKhau { get; set; } = string.Empty;
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;
    [Display(Name="Vai trò")]
    public VaiTro VaiTro { get; set; }
    [Display(Name="Kích hoạt")]
    public bool KichHoat { get; set; } = true;
}
