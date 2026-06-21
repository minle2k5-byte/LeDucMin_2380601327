using System.ComponentModel.DataAnnotations;
namespace QuanLySinhVien.Models;

public class HocPhan
{
    public int Id { get; set; }
    [Required, Display(Name="Mã học phần")]
    public string MaHocPhan { get; set; } = string.Empty;
    [Required, Display(Name="Tên học phần")]
    public string TenHocPhan { get; set; } = string.Empty;
    [Range(1,10), Display(Name="Số tín chỉ")]
    public int SoTinChi { get; set; }
    [Display(Name="Số tiết")]
    public int SoTiet { get; set; }
    [Display(Name="Điều kiện tiên quyết")]
    public string? DieuKienTienQuyet { get; set; }
    public bool DaXoa { get; set; } = false;
}
