using System.ComponentModel.DataAnnotations;
namespace QuanLySinhVien.Models;

public class DangKyHocPhan
{
    public int Id { get; set; }
    public int SinhVienId { get; set; }
    public SinhVien? SinhVien { get; set; }

    public int LopHocPhanId { get; set; }
    public LopHocPhan? LopHocPhan { get; set; }
    [Display(Name="Ngày đăng ký")]
    public DateTime NgayDangKy { get; set; } = DateTime.Now;
    public TrangThaiDangKy TrangThai { get; set; } = TrangThaiDangKy.DaDangKy;
}
