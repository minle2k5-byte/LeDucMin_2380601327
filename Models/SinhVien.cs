using System.ComponentModel.DataAnnotations;
namespace QuanLySinhVien.Models;

public class SinhVien
{
    public int Id { get; set; }
    [Required, Display(Name="MSSV")]
    public string MSSV { get; set; } = string.Empty;
    [Required, Display(Name="Họ tên")]
    public string HoTen { get; set; } = string.Empty;
    [DataType(DataType.Date), Display(Name="Ngày sinh")]
    public DateTime NgaySinh { get; set; } = DateTime.Today.AddYears(-18);
    [Display(Name="Giới tính")]
    public GioiTinh GioiTinh { get; set; } = GioiTinh.Nam;
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;
    [Display(Name="Số điện thoại")]
    public string? SoDienThoai { get; set; }
    [Display(Name="Địa chỉ")]
    public string? DiaChi { get; set; }
    [Display(Name="Lớp")]
    public int? LopId { get; set; }
    public Lop? Lop { get; set; }
    public int? KhoaId { get; set; }
    public Khoa? Khoa { get; set; }

    [Display(Name = "Tài khoản")]
    public int? NguoiDungId { get; set; }

    public NguoiDung? NguoiDung { get; set; }
    public bool DaXoa { get; set; } = false;
}
