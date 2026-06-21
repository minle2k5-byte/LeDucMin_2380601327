using System.ComponentModel.DataAnnotations;
namespace QuanLySinhVien.Models;

public class Khoa
{
    public int Id { get; set; }
    [Required, Display(Name="Mã khoa")]
    public string MaKhoa { get; set; } = string.Empty;
    [Required, Display(Name="Tên khoa")]
    public string TenKhoa { get; set; } = string.Empty;
    [Display(Name="Mô tả")]
    public string? MoTa { get; set; }
    public List<Lop> Lops { get; set; } = new();
}
