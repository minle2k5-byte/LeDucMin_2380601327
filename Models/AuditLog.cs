namespace QuanLySinhVien.Models;

public class AuditLog
{
    public int Id { get; set; }

    public DateTime ThoiGian { get; set; } = DateTime.Now;

    public string NguoiThucHien { get; set; } = "";

    public string HanhDong { get; set; } = "";

    public string BangDuLieu { get; set; } = "";

    public string? DuLieuCu { get; set; }

    public string? DuLieuMoi { get; set; }
}
