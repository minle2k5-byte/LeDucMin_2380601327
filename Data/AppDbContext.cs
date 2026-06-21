using Microsoft.EntityFrameworkCore;
using QuanLySinhVien.Models;

namespace QuanLySinhVien.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<NguoiDung> NguoiDungs => Set<NguoiDung>();
    public DbSet<Khoa> Khoas => Set<Khoa>();
    public DbSet<Lop> Lops => Set<Lop>();
    public DbSet<SinhVien> SinhViens => Set<SinhVien>();
    public DbSet<GiangVien> GiangViens => Set<GiangVien>();
    public DbSet<HocPhan> HocPhans => Set<HocPhan>();
    public DbSet<HocKy> HocKys => Set<HocKy>();
    public DbSet<LopHocPhan> LopHocPhans => Set<LopHocPhan>();
    public DbSet<LichHoc> LichHocs => Set<LichHoc>();
    public DbSet<DangKyHocPhan> DangKyHocPhans => Set<DangKyHocPhan>();
    public DbSet<Diem> Diems => Set<Diem>();
    public DbSet<ChuyenCan> ChuyenCans => Set<ChuyenCan>();
    public DbSet<ThongBao> ThongBaos => Set<ThongBao>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<LichThi> LichThis { get; set; }
    public DbSet<HocPhi> HocPhis { get; set; }
    public DbSet<HocPhanTienQuyet> HocPhanTienQuyets { get; set; }
    public DbSet<ChungChi> ChungChis { get; set; }
    public DbSet<NamHoc> NamHocs { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<NguoiDung>().HasIndex(x => x.TenDangNhap).IsUnique();
        modelBuilder.Entity<SinhVien>().HasIndex(x => x.MSSV).IsUnique();
        modelBuilder.Entity<GiangVien>().HasIndex(x => x.MaGV).IsUnique();
        modelBuilder.Entity<Khoa>().HasIndex(x => x.MaKhoa).IsUnique();
        modelBuilder.Entity<HocPhan>().HasIndex(x => x.MaHocPhan).IsUnique();

        modelBuilder.Entity<HocPhanTienQuyet>()
            .HasOne(x => x.HocPhan)
            .WithMany()
            .HasForeignKey(x => x.HocPhanId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<HocPhanTienQuyet>()
            .HasOne(x => x.HocPhanYeuCau)
            .WithMany()
            .HasForeignKey(x => x.HocPhanYeuCauId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<GiangVien>()
            .HasOne(x => x.NguoiDung)
            .WithMany()
            .HasForeignKey(x => x.NguoiDungId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<SinhVien>()
            .HasOne(x => x.NguoiDung)
            .WithMany()
            .HasForeignKey(x => x.NguoiDungId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<LichHoc>()
            .HasOne(x => x.LopHocPhan)
            .WithMany(x => x.LichHocs)
            .HasForeignKey(x => x.LopHocPhanId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
