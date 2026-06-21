using System.ComponentModel.DataAnnotations;
namespace QuanLySinhVien.Models;

public class Lop
{
    public int Id { get; set; }
    [Required, Display(Name="Mã lớp")]
    public string MaLop { get; set; } = string.Empty;
    [Required, Display(Name="Tên lớp")]
    public string TenLop { get; set; } = string.Empty;
    [Display(Name="Khóa")]
    public string? KhoaHoc { get; set; }
    [Display(Name="Khoa")]
    public int KhoaId { get; set; }
    public Khoa? Khoa { get; set; }
    
    public List<SinhVien> SinhViens { get; set; } = new();
    public bool DaXoa { get; set; } = false;
}
