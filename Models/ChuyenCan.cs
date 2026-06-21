namespace QuanLySinhVien.Models;

public class ChuyenCan
{
    public int Id { get; set; }
    public int SinhVienId { get; set; }
    public SinhVien? SinhVien { get; set; }
    public int LopHocPhanId { get; set; }
    public LopHocPhan? LopHocPhan { get; set; }
    public DateTime NgayDiemDanh { get; set; } = DateTime.Today;
    public TrangThaiDiemDanh TrangThai { get; set; } = TrangThaiDiemDanh.CoMat;
    public string? GhiChu { get; set; }
}
