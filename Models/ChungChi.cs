using System.ComponentModel.DataAnnotations;

namespace QuanLySinhVien.Models;

public class ChungChi
{
    public int Id { get; set; }

    public int SinhVienId { get; set; }
    public SinhVien? SinhVien { get; set; }

    public string TenChungChi { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    public DateTime NgayNop { get; set; } = DateTime.Now;

    public string TepDinhKem { get; set; } = string.Empty;

    public string TrangThai { get; set; } = "Chờ duyệt";
}