using System.ComponentModel.DataAnnotations;

namespace QuanLySinhVien.Models;

public class LichHoc
{
    public int Id { get; set; }

    public int LopHocPhanId { get; set; }
    public LopHocPhan? LopHocPhan { get; set; }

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
