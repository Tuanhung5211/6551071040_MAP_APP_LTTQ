using Microsoft.EntityFrameworkCore;

namespace HotelManagement.Models;

public partial class HotelManagementContext : DbContext
{
    public HotelManagementContext(DbContextOptions<HotelManagementContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Ctdp> Ctdps { get; set; }
    public virtual DbSet<Ctdv> Ctdvs { get; set; }
    public virtual DbSet<Cttn> Cttns { get; set; }
    public virtual DbSet<DichVu> DichVus { get; set; }
    public virtual DbSet<HoaDon> HoaDons { get; set; }
    public virtual DbSet<KhachHang> KhachHangs { get; set; }
    public virtual DbSet<LoaiPhong> LoaiPhongs { get; set; }
    public virtual DbSet<NhanVien> NhanViens { get; set; }
    public virtual DbSet<PhieuThue> PhieuThues { get; set; }
    public virtual DbSet<Phong> Phongs { get; set; }
    public virtual DbSet<TaiKhoan> TaiKhoans { get; set; }
    public virtual DbSet<TienNghi> TienNghis { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Ctdp>(e =>
        {
            e.ToTable("CTDP");
            e.HasKey(x => x.MaCtdp);
            e.HasOne(x => x.MaPhNavigation).WithMany(p => p.Ctdps)
             .HasForeignKey(x => x.MaPh).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.MaPtNavigation).WithMany(p => p.Ctdps)
             .HasForeignKey(x => x.MaPt).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Ctdv>(e =>
        {
            e.ToTable("CTDV");
            e.HasKey(x => new { x.MaCtdp, x.MaDv, x.DonGia });
            e.HasOne(x => x.MaCtdpNavigation).WithMany(c => c.Ctdvs)
             .HasForeignKey(x => x.MaCtdp).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.MaDvNavigation).WithMany(d => d.Ctdvs)
             .HasForeignKey(x => x.MaDv).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Cttn>(e =>
        {
            e.ToTable("CTTN");
            e.HasKey(x => new { x.MaLph, x.MaTn });
            e.HasOne(x => x.MaLphNavigation).WithMany(l => l.Cttns)
             .HasForeignKey(x => x.MaLph).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.MaTnNavigation).WithMany(t => t.Cttns)
             .HasForeignKey(x => x.MaTn).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<DichVu>(e =>
        {
            e.ToTable("DichVu");
            e.HasKey(x => x.MaDv);
        });

        modelBuilder.Entity<HoaDon>(e =>
        {
            e.ToTable("HoaDon");
            e.HasKey(x => x.MaHd);
            e.HasOne(x => x.MaCtdpNavigation).WithMany(c => c.HoaDons)
             .HasForeignKey(x => x.MaCtdp).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.MaNvNavigation).WithMany(n => n.HoaDons)
             .HasForeignKey(x => x.MaNv).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<KhachHang>(e =>
        {
            e.ToTable("KhachHang");
            e.HasKey(x => x.MaKh);
        });

        modelBuilder.Entity<LoaiPhong>(e =>
        {
            e.ToTable("LoaiPhong");
            e.HasKey(x => x.MaLph);
        });

        modelBuilder.Entity<NhanVien>(e =>
        {
            e.ToTable("NhanVien");
            e.HasKey(x => x.MaNv);
        });

        modelBuilder.Entity<PhieuThue>(e =>
        {
            e.ToTable("PhieuThue");
            e.HasKey(x => x.MaPt);
            e.HasOne(x => x.MaKhNavigation).WithMany(k => k.PhieuThues)
             .HasForeignKey(x => x.MaKh).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.MaNvNavigation).WithMany(n => n.PhieuThues)
             .HasForeignKey(x => x.MaNv).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Phong>(e =>
        {
            e.ToTable("Phong");
            e.HasKey(x => x.MaPh);
            e.HasOne(x => x.MaLphNavigation).WithMany(l => l.Phongs)
             .HasForeignKey(x => x.MaLph).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<TaiKhoan>(e =>
        {
            e.ToTable("TaiKhoan");
            e.HasKey(x => x.TenTk);
            e.HasOne(x => x.MaNvNavigation).WithMany(n => n.TaiKhoans)
             .HasForeignKey(x => x.MaNv).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<TienNghi>(e =>
        {
            e.ToTable("TienNghi");
            e.HasKey(x => x.MaTn);
        });

        base.OnModelCreating(modelBuilder);
    }
}
