using System.ComponentModel.DataAnnotations;
namespace QuanLySinhVien.Models;

public class HocKy
{
    public int Id { get; set; }

    public string TenHocKy { get; set; } = string.Empty;

    public int NamHocId { get; set; }
    public NamHoc? NamHoc { get; set; }

    public bool DangMoDangKy { get; set; }
}
