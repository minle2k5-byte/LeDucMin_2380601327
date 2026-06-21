using System.ComponentModel.DataAnnotations;

namespace QuanLySinhVien.Models;

public class LopHocPhan
{
    public int Id { get; set; }

    [Display(Name = "Học phần")]
    public int HocPhanId { get; set; }
    public HocPhan? HocPhan { get; set; }

    [Display(Name = "Giảng viên")]
    public int? GiangVienId { get; set; }
    public GiangVien? GiangVien { get; set; }

    [Display(Name = "Học kỳ")]
    public int HocKyId { get; set; }
    public HocKy? HocKy { get; set; }

    [Display(Name = "Sĩ số tối đa")]
    public int SiSoToiDa { get; set; } = 50;

    [Display(Name = "Ngày mở đăng ký")]
    [DataType(DataType.Date)]
    public DateTime? NgayMoDangKy { get; set; }

    [Display(Name = "Ngày đóng đăng ký")]
    [DataType(DataType.Date)]
    public DateTime? NgayDongDangKy { get; set; }

  
    public List<LichHoc> LichHocs { get; set; } = new();

    [Display(Name = "Thứ")]
    public string Thu { get; set; } = "Thứ 2";

    [Display(Name = "Tiết bắt đầu")]
    public int TietBatDau { get; set; } = 1;

    [Display(Name = "Tiết kết thúc")]
    public int TietKetThuc { get; set; } = 3;

    [Display(Name = "Phòng học")]
    public string? PhongHoc { get; set; }

    [Display(Name = "Ngày học")]
    [DataType(DataType.Date)]
    public DateTime? NgayHoc { get; set; }
}
