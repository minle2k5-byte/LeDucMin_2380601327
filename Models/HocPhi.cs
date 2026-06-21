namespace QuanLySinhVien.Models;

public class HocPhi
{
    public int Id { get; set; }

    public int SinhVienId { get; set; }
    public SinhVien? SinhVien { get; set; }

    public int HocKyId { get; set; }
    public HocKy? HocKy { get; set; }

    public int TongTinChi { get; set; }

    public decimal DonGiaTinChi { get; set; } = 1300000;

    public decimal SoTien { get; set; }

    public bool DaThanhToan { get; set; } = false;
}