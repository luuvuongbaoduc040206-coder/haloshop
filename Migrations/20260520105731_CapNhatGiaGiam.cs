using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LuuVuongBaoDuc_DH24TIN07_BaoCao.Migrations
{
    /// <inheritdoc />
    public partial class CapNhatGiaGiam : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // migrationBuilder.CreateTable(
            //     name: "LienHe",
            //     columns: table => new
            //     {
            //         MaLienHe = table.Column<int>(type: "int", nullable: false)
            //             .Annotation("SqlServer:Identity", "1, 1"),
            //         HoTen = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
            //         Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
            //         TieuDe = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
            //         NoiDung = table.Column<string>(type: "nvarchar(max)", nullable: true),
            //         NgayGui = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
            //         DaTraLoi = table.Column<bool>(type: "bit", nullable: true, defaultValue: false)
            //     },
            //     constraints: table =>
            //     {
            //         table.PrimaryKey("PK_LienHe", x => x.MaLienHe);
            //     });

            // migrationBuilder.CreateTable(
            //     name: "LoaiHang",
            //     columns: table => new
            //     {
            //         MaLoai = table.Column<int>(type: "int", nullable: false)
            //             .Annotation("SqlServer:Identity", "1, 1"),
            //         TenLoai = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
            //         MaLoaiCha = table.Column<int>(type: "int", nullable: true)
            //     },
            //     constraints: table =>
            //     {
            //         table.PrimaryKey("PK_LoaiHang", x => x.MaLoai);
            //         table.ForeignKey(
            //             name: "FK_LoaiHang_Parent",
            //             column: x => x.MaLoaiCha,
            //             principalTable: "LoaiHang",
            //             principalColumn: "MaLoai");
            //     });

            // migrationBuilder.CreateTable(
            //     name: "VaiTro",
            //     columns: table => new
            //     {
            //         MaVaiTro = table.Column<int>(type: "int", nullable: false)
            //             .Annotation("SqlServer:Identity", "1, 1"),
            //         TenVaiTro = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
            //     },
            //     constraints: table =>
            //     {
            //         table.PrimaryKey("PK_VaiTro", x => x.MaVaiTro);
            //     });

            // migrationBuilder.CreateTable(
            //     name: "SanPham",
            //     columns: table => new
            //     {
            //         MaSanPham = table.Column<int>(type: "int", nullable: false)
            //             .Annotation("SqlServer:Identity", "1, 1"),
            //         TenSanPham = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
            //         Gia = table.Column<decimal>(type: "decimal(18,0)", nullable: false),
            //         GiaGiam = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
            //         SoLuongTon = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
            //         HinhAnh = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
            //         MoTaShort = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
            //         MoTa = table.Column<string>(type: "nvarchar(max)", nullable: true),
            //         MoTaFull = table.Column<string>(type: "nvarchar(max)", nullable: true),
            //         HeMay = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
            //         TheLoai = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
            //         NhaSanXuat = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
            //         TinhTrang = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
            //         MaLoai = table.Column<int>(type: "int", nullable: true),
            //         NgayTao = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())")
            //     },
            //     constraints: table =>
            //     {
            //         table.PrimaryKey("PK_SanPham", x => x.MaSanPham);
            //         table.ForeignKey(
            //             name: "FK__SanPham__MaLoai__571DF1D5",
            //             column: x => x.MaLoai,
            //             principalTable: "LoaiHang",
            //             principalColumn: "MaLoai");
            //     });

            // migrationBuilder.CreateTable(
            //     name: "NguoiDung",
            //     columns: table => new
            //     {
            //         MaNguoiDung = table.Column<int>(type: "int", nullable: false)
            //             .Annotation("SqlServer:Identity", "1, 1"),
            //         TenDangNhap = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
            //         MatKhau = table.Column<string>(type: "nvarchar(max)", nullable: false),
            //         HoTen = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
            //         Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
            //         SoDienThoai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
            //         DiaChi = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
            //         Avatar = table.Column<string>(type: "nvarchar(max)", nullable: true),
            //         MaOTP = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
            //         IsVerified = table.Column<bool>(type: "bit", nullable: true, defaultValue: false),
            //         ThoiGianHetHanOtp = table.Column<DateTime>(type: "datetime", nullable: true),
            //         MaVaiTro = table.Column<int>(type: "int", nullable: true),
            //         NgayTao = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
            //         PasswordSalt = table.Column<string>(type: "nvarchar(max)", nullable: true)
            //     },
            //     constraints: table =>
            //     {
            //         table.PrimaryKey("PK_NguoiDung", x => x.MaNguoiDung);
            //         table.ForeignKey(
            //             name: "FK__NguoiDung__MaVai__4F7CD00D",
            //             column: x => x.MaVaiTro,
            //             principalTable: "VaiTro",
            //             principalColumn: "MaVaiTro");
            //     });

            // migrationBuilder.CreateTable(
            //     name: "BinhLuan",
            //     columns: table => new
            //     {
            //         MaBinhLuan = table.Column<int>(type: "int", nullable: false)
            //             .Annotation("SqlServer:Identity", "1, 1"),
            //         NoiDung = table.Column<string>(type: "nvarchar(max)", nullable: false),
            //         NgayGui = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
            //         LoaiBinhLuan = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
            //         SoSao = table.Column<int>(type: "int", nullable: true, defaultValue: 5),
            //         TrangThai = table.Column<bool>(type: "bit", nullable: true, defaultValue: true),
            //         MaSanPham = table.Column<int>(type: "int", nullable: true),
            //         MaNguoiDung = table.Column<int>(type: "int", nullable: true)
            //     },
            //     constraints: table =>
            //     {
            //         table.PrimaryKey("PK_BinhLuan", x => x.MaBinhLuan);
            //         table.ForeignKey(
            //             name: "FK__BinhLuan__MaNguo__66603565",
            //             column: x => x.MaNguoiDung,
            //             principalTable: "NguoiDung",
            //             principalColumn: "MaNguoiDung");
            //         table.ForeignKey(
            //             name: "FK__BinhLuan__MaSanP__656C112C",
            //             column: x => x.MaSanPham,
            //             principalTable: "SanPham",
            //             principalColumn: "MaSanPham");
            //     });

            // migrationBuilder.CreateTable(
            //     name: "DonHang",
            //     columns: table => new
            //     {
            //         MaDonHang = table.Column<int>(type: "int", nullable: false)
            //             .Annotation("SqlServer:Identity", "1, 1"),
            //         NgayDat = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())"),
            //         TrangThai = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
            //         TongTien = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
            //         HoTenNguoiNhan = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
            //         SDTNguoiNhan = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
            //         DiaChiGiaoHang = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
            //         GhiChu = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
            //         HinhThucThanhToan = table.Column<string>(type: "nvarchar(max)", nullable: true),
            //         MaNguoiDung = table.Column<int>(type: "int", nullable: true)
            //     },
            //     constraints: table =>
            //     {
            //         table.PrimaryKey("PK_DonHang", x => x.MaDonHang);
            //         table.ForeignKey(
            //             name: "FK__DonHang__MaNguoi__5BE2A6F2",
            //             column: x => x.MaNguoiDung,
            //             principalTable: "NguoiDung",
            //             principalColumn: "MaNguoiDung");
            //     });

            // migrationBuilder.CreateTable(
            //     name: "ChiTietDonHang",
            //     columns: table => new
            //     {
            //         MaChiTiet = table.Column<int>(type: "int", nullable: false)
            //             .Annotation("SqlServer:Identity", "1, 1"),
            //         MaDonHang = table.Column<int>(type: "int", nullable: true),
            //         MaSanPham = table.Column<int>(type: "int", nullable: true),
            //         SoLuong = table.Column<int>(type: "int", nullable: true),
            //         DonGia = table.Column<decimal>(type: "decimal(18,2)", nullable: true)
            //     },
            //     constraints: table =>
            //     {
            //         table.PrimaryKey("PK_ChiTietDonHang", x => x.MaChiTiet);
            //         table.ForeignKey(
            //             name: "FK__ChiTietDo__MaDon__5EBF139D",
            //             column: x => x.MaDonHang,
            //             principalTable: "DonHang",
            //             principalColumn: "MaDonHang");
            //         table.ForeignKey(
            //             name: "FK__ChiTietDo__MaSan__5FB337D6",
            //             column: x => x.MaSanPham,
            //             principalTable: "SanPham",
            //             principalColumn: "MaSanPham");
            //     });

            // migrationBuilder.CreateIndex(
            //     name: "IX_BinhLuan_MaNguoiDung",
            //     table: "BinhLuan",
            //     column: "MaNguoiDung");

            // migrationBuilder.CreateIndex(
            //     name: "IX_BinhLuan_MaSanPham",
            //     table: "BinhLuan",
            //     column: "MaSanPham");

            // migrationBuilder.CreateIndex(
            //     name: "IX_ChiTietDonHang_MaDonHang",
            //     table: "ChiTietDonHang",
            //     column: "MaDonHang");

            // migrationBuilder.CreateIndex(
            //     name: "IX_ChiTietDonHang_MaSanPham",
            //     table: "ChiTietDonHang",
            //     column: "MaSanPham");

            // migrationBuilder.CreateIndex(
            //     name: "IX_DonHang_MaNguoiDung",
            //     table: "DonHang",
            //     column: "MaNguoiDung");

            // migrationBuilder.CreateIndex(
            //     name: "IX_LoaiHang_MaLoaiCha",
            //     table: "LoaiHang",
            //     column: "MaLoaiCha");

            // migrationBuilder.CreateIndex(
            //     name: "IX_NguoiDung_Email",
            //     table: "NguoiDung",
            //     column: "Email",
            //     unique: true);

            // migrationBuilder.CreateIndex(
            //     name: "IX_NguoiDung_MaVaiTro",
            //     table: "NguoiDung",
            //     column: "MaVaiTro");

            // migrationBuilder.CreateIndex(
            //     name: "IX_NguoiDung_TenDangNhap",
            //     table: "NguoiDung",
            //     column: "TenDangNhap",
            //     unique: true);

            // migrationBuilder.CreateIndex(
            //     name: "IX_SanPham_MaLoai",
            //     table: "SanPham",
            //     column: "MaLoai");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // migrationBuilder.DropTable(
            //     name: "BinhLuan");

            // migrationBuilder.DropTable(
            //     name: "ChiTietDonHang");

            // migrationBuilder.DropTable(
            //     name: "LienHe");

            // migrationBuilder.DropTable(
            //     name: "DonHang");

            // migrationBuilder.DropTable(
            //     name: "SanPham");

            // migrationBuilder.DropTable(
            //     name: "NguoiDung");

            // migrationBuilder.DropTable(
            //     name: "LoaiHang");

            // migrationBuilder.DropTable(
            //     name: "VaiTro");
        }
    }
}
