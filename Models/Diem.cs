using System.ComponentModel.DataAnnotations;

namespace QuanLySinhVien.Models;

public class Diem
{
    public int Id { get; set; }

    public int SinhVienId { get; set; }
    public SinhVien? SinhVien { get; set; }

    public int LopHocPhanId { get; set; }
    public LopHocPhan? LopHocPhan { get; set; }

    [Range(0, 10)]
    [Display(Name = "Điểm chuyên cần")]
    public double DiemChuyenCan { get; set; }

    [Range(0, 10)]
    [Display(Name = "Điểm giữa kỳ")]
    public double DiemGiuaKy { get; set; }

    [Range(0, 10)]
    [Display(Name = "Điểm bài tập cá nhân")]
    public double DiemBaiTapCaNhan { get; set; }

    [Range(0, 10)]
    [Display(Name = "Điểm cuối kỳ")]
    public double DiemCuoiKy { get; set; }

    [Display(Name = "Điểm quá trình")]
    public double DiemQuaTrinh =>
        Math.Round(
            DiemChuyenCan * 0.3 +
            DiemGiuaKy * 0.3 +
            DiemBaiTapCaNhan * 0.4,
            2);

    [Display(Name = "Điểm tổng kết")]
    public double DiemTongKet =>
        Math.Round(
            DiemQuaTrinh * 0.5 +
            DiemCuoiKy * 0.5,
            2);
}