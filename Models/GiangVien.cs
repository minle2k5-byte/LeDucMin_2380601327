using System.ComponentModel.DataAnnotations;
namespace QuanLySinhVien.Models;

public class GiangVien
{
    public int Id { get; set; }
    [Required, Display(Name="Mã GV")]
    public string MaGV { get; set; } = string.Empty;
    [Required, Display(Name="Họ tên")]
    public string HoTen { get; set; } = string.Empty;
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;
    [Display(Name="Chuyên ngành")]
    public string? ChuyenNganh { get; set; }
    [Display(Name="Khoa")]
    public int? KhoaId { get; set; }
    public Khoa? Khoa { get; set; }
    public int? NguoiDungId { get; set; }
    public NguoiDung? NguoiDung { get; set; }
    public bool DaXoa { get; set; } = false;
}
