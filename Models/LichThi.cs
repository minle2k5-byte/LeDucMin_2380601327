using System.ComponentModel.DataAnnotations;

namespace QuanLySinhVien.Models;

public class LichThi
{
    public int Id { get; set; }

    public int HocPhanId { get; set; }
    public HocPhan? HocPhan { get; set; }

    public int GiangVienId { get; set; }
    public GiangVien? GiangVien { get; set; }

    [DataType(DataType.Date)]
    public DateTime NgayThi { get; set; }

    public string GioThi { get; set; } = string.Empty;

    public string PhongThi { get; set; } = string.Empty;

    public string HinhThucThi { get; set; } = string.Empty;
}