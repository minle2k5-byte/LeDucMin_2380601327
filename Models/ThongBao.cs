using System.ComponentModel.DataAnnotations;
namespace QuanLySinhVien.Models;

public class ThongBao
{
    public int Id { get; set; }
    [Required, Display(Name="Tiêu đề")]
    public string TieuDe { get; set; } = string.Empty;
    [Required, Display(Name="Nội dung")]
    public string NoiDung { get; set; } = string.Empty;
    [Display(Name="Người gửi")]
    public string NguoiGui { get; set; } = "Admin";
    [Display(Name="Ngày gửi")]
    public DateTime NgayGui { get; set; } = DateTime.Now;
}
