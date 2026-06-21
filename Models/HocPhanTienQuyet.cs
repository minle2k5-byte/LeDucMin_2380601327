namespace QuanLySinhVien.Models;

public class HocPhanTienQuyet
{
    public int Id { get; set; }

    public int HocPhanId { get; set; }
    public HocPhan? HocPhan { get; set; }

    public int HocPhanYeuCauId { get; set; }
    public HocPhan? HocPhanYeuCau { get; set; }
}