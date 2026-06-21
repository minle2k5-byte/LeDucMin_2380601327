using System.ComponentModel.DataAnnotations;
namespace QuanLySinhVien.ViewModels;
public class DangNhapVM
{
    [Required, Display(Name="Tên đăng nhập")]
    public string TenDangNhap { get; set; } = string.Empty;
    [Required, DataType(DataType.Password), Display(Name="Mật khẩu")]
    public string MatKhau { get; set; } = string.Empty;
}
