using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace LuuVuongBaoDuc_DH24TIN07_BaoCao.Models;

public partial class QuanLyHaloGameContext : DbContext
{
    public QuanLyHaloGameContext()
    {
    }

    public QuanLyHaloGameContext(DbContextOptions<QuanLyHaloGameContext> options)
        : base(options)
    {
    }

    // Các bảng dữ liệu (DbSet)
    public virtual DbSet<BinhLuan> BinhLuans { get; set; }
    public virtual DbSet<ChiTietDonHang> ChiTietDonHangs { get; set; }
    public virtual DbSet<DonHang> DonHangs { get; set; }
    public virtual DbSet<LienHe> LienHes { get; set; }
    public virtual DbSet<LoaiHang> LoaiHangs { get; set; }
    public virtual DbSet<NguoiDung> NguoiDungs { get; set; }
    public virtual DbSet<SanPham> SanPhams { get; set; }
    public virtual DbSet<VaiTro> VaiTros { get; set; }
    public virtual DbSet<ThongBao> ThongBaos { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            // Chuỗi kết nối chuẩn trỏ thẳng vào Database HaloGame
            optionsBuilder.UseSqlServer("Server=LAPTOP-FTD0SJ16\\SQLEXPRESS;Database=QuanLyHaloGame;User Id=sa;Password=123;TrustServerCertificate=True;MultipleActiveResultSets=True;");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Thêm đoạn này vào trong OnModelCreating
        modelBuilder.Entity<ThongBao>(entity =>
        {
            entity.HasKey(e => e.MaThongBao);
            entity.ToTable("ThongBao");
            entity.Property(e => e.NoiDung).HasMaxLength(500);
            entity.Property(e => e.NgayTao).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.IsRead).HasDefaultValue(false);

            entity.HasOne(d => d.MaNguoiDungNavigation)
                .WithMany() // Nếu NguoiDung không có collection ThongBao thì để trống
                .HasForeignKey(d => d.MaNguoiDung)
                .HasConstraintName("FK_ThongBao_NguoiDung");
        });
        // 1. Cấu hình BÌNH LUẬN
        modelBuilder.Entity<BinhLuan>(entity =>
        {
            entity.HasKey(e => e.MaBinhLuan);
            entity.ToTable("BinhLuan");
            entity.Property(e => e.LoaiBinhLuan).HasMaxLength(20);
            entity.Property(e => e.NgayGui).HasDefaultValueSql("(getdate())").HasColumnType("datetime");
            entity.Property(e => e.SoSao).HasDefaultValue(5);
            entity.Property(e => e.TrangThai).HasDefaultValue(true);

            entity.HasOne(d => d.MaNguoiDungNavigation).WithMany(p => p.BinhLuans)
                .HasForeignKey(d => d.MaNguoiDung)
                .HasConstraintName("FK__BinhLuan__MaNguo__66603565");

            entity.HasOne(d => d.MaSanPhamNavigation).WithMany(p => p.BinhLuans)
                .HasForeignKey(d => d.MaSanPham)
                .HasConstraintName("FK__BinhLuan__MaSanP__656C112C");
        });

        // 2. Cấu hình CHI TIẾT ĐƠN HÀNG
        modelBuilder.Entity<ChiTietDonHang>(entity =>
        {
            entity.HasKey(e => e.MaChiTiet);
            entity.ToTable("ChiTietDonHang");
            entity.Property(e => e.DonGia).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.MaDonHangNavigation).WithMany(p => p.ChiTietDonHangs)
                .HasForeignKey(d => d.MaDonHang)
                .HasConstraintName("FK__ChiTietDo__MaDon__5EBF139D");

            entity.HasOne(d => d.MaSanPhamNavigation).WithMany(p => p.ChiTietDonHangs)
                .HasForeignKey(d => d.MaSanPham)
                .HasConstraintName("FK__ChiTietDo__MaSan__5FB337D6");
        });

        // 3. Cấu hình ĐƠN HÀNG
        modelBuilder.Entity<DonHang>(entity =>
        {
            entity.HasKey(e => e.MaDonHang);
            entity.ToTable("DonHang");
            entity.Property(e => e.DiaChiGiaoHang).HasMaxLength(255);
            entity.Property(e => e.GhiChu).HasMaxLength(255);
            entity.Property(e => e.HoTenNguoiNhan).HasMaxLength(100);
            entity.Property(e => e.NgayDat).HasDefaultValueSql("(getdate())").HasColumnType("datetime");
            entity.Property(e => e.SdtnguoiNhan).HasMaxLength(20).HasColumnName("SDTNguoiNhan");
            entity.Property(e => e.TongTien).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TrangThai).HasMaxLength(50);

            entity.HasOne(d => d.MaNguoiDungNavigation).WithMany(p => p.DonHangs)
                .HasForeignKey(d => d.MaNguoiDung)
                .HasConstraintName("FK__DonHang__MaNguoi__5BE2A6F2");
        });

        // 4. Cấu hình LIÊN HỆ
        modelBuilder.Entity<LienHe>(entity =>
        {
            entity.HasKey(e => e.MaLienHe);
            entity.ToTable("LienHe");
            entity.Property(e => e.DaTraLoi).HasDefaultValue(false);
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.HoTen).HasMaxLength(100);
            entity.Property(e => e.NgayGui).HasDefaultValueSql("(getdate())").HasColumnType("datetime");
            entity.Property(e => e.TieuDe).HasMaxLength(200);
        });

        // 5. Cấu hình LOẠI HÀNG
        modelBuilder.Entity<LoaiHang>(entity =>
        {
            entity.HasKey(e => e.MaLoai);
            entity.ToTable("LoaiHang");
            entity.Property(e => e.TenLoai).HasMaxLength(100);
            entity.HasOne(d => d.MaLoaiChaNavigation).WithMany(p => p.InverseMaLoaiChaNavigation)
                .HasForeignKey(d => d.MaLoaiCha)
                .HasConstraintName("FK_LoaiHang_Parent");
        });

        // 6. Cấu hình NGƯỜI DÙNG (Mapping OTP & Verified)
        modelBuilder.Entity<NguoiDung>(entity =>
        {
            entity.HasKey(e => e.MaNguoiDung);
            entity.ToTable("NguoiDung");

            entity.HasIndex(e => e.TenDangNhap).IsUnique();
            entity.HasIndex(e => e.Email).IsUnique();

            entity.Property(e => e.DiaChi).HasMaxLength(255);
            entity.Property(e => e.Email).HasMaxLength(100).IsRequired();
            entity.Property(e => e.HoTen).HasMaxLength(100);
            entity.Property(e => e.MatKhau).IsRequired(); // Cột mật khẩu là bắt buộc
            
            // Cấu hình cột OTP và Trạng thái xác thực
            entity.Property(e => e.IsVerified).HasDefaultValue(false);
            entity.Property(e => e.MaOtp).HasMaxLength(10).HasColumnName("MaOTP");
            entity.Property(e => e.ThoiGianHetHanOtp).HasColumnType("datetime");

            entity.Property(e => e.NgayTao).HasDefaultValueSql("(getdate())").HasColumnType("datetime");
            entity.Property(e => e.SoDienThoai).HasMaxLength(20);
            entity.Property(e => e.TenDangNhap).HasMaxLength(50).IsRequired();

            entity.HasOne(d => d.MaVaiTroNavigation).WithMany(p => p.NguoiDungs)
                .HasForeignKey(d => d.MaVaiTro)
                .HasConstraintName("FK__NguoiDung__MaVai__4F7CD00D");
        });

        // 7. Cấu hình SẢN PHẨM
        modelBuilder.Entity<SanPham>(entity =>
        {
            entity.HasKey(e => e.MaSanPham);
            entity.ToTable("SanPham");
            entity.Property(e => e.Gia).HasColumnType("decimal(18, 0)");
            // Sửa dòng 149-151 thành:
            entity.Property(e => e.GiaGiam)
                .HasColumnName("GiaGiam")
                .HasColumnType("decimal(18, 2)"); // Sửa số 0 thành số 2 để khớp với SQL
            entity.Property(e => e.HeMay).HasMaxLength(50);
            entity.Property(e => e.HinhAnh).HasMaxLength(255);
            entity.Property(e => e.MoTaShort).HasMaxLength(500);
            entity.Property(e => e.NgayTao).HasDefaultValueSql("(getdate())").HasColumnType("datetime");
            entity.Property(e => e.NhaSanXuat).HasMaxLength(100);
            entity.Property(e => e.SoLuongTon).HasDefaultValue(0);
            entity.Property(e => e.TenSanPham).HasMaxLength(200);
            entity.Property(e => e.TheLoai).HasMaxLength(100);
            entity.Property(e => e.TinhTrang).HasMaxLength(50);

            entity.HasOne(d => d.MaLoaiNavigation).WithMany(p => p.SanPhams)
                .HasForeignKey(d => d.MaLoai)
                .HasConstraintName("FK__SanPham__MaLoai__571DF1D5");
        });

        // 8. Cấu hình VAI TRÒ
        modelBuilder.Entity<VaiTro>(entity =>
        {
            entity.HasKey(e => e.MaVaiTro);
            entity.ToTable("VaiTro");
            entity.Property(e => e.TenVaiTro).HasMaxLength(50);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}