using System.ComponentModel.DataAnnotations;

namespace QuanLySinhVien.Models;

public class NamHoc
{
    public int Id { get; set; }

    [Display(Name = "Ngày bắt đầu")]
    [DataType(DataType.Date)]
    public DateTime NgayBatDau { get; set; }

    [Display(Name = "Ngày kết thúc")]
    [DataType(DataType.Date)]
    public DateTime NgayKetThuc { get; set; }

    public bool DangMo { get; set; } = true;

    public string TenNamHoc => $"{NgayBatDau.Year}-{NgayKetThuc.Year}";
}