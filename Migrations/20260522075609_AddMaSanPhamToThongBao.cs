using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LuuVuongBaoDuc_DH24TIN07_BaoCao.Migrations
{
    /// <inheritdoc />
    public partial class AddMaSanPhamToThongBao : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
            name: "ThongBao",
            columns: table => new
            {
                MaThongBao = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                MaNguoiDung = table.Column<int>(type: "int", nullable: true),
                NoiDung = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                NgayTao = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "(getdate())"),
                IsRead = table.Column<bool>(type: "bit", nullable: true, defaultValue: false),
                MaSanPham = table.Column<int>(type: "int", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ThongBao", x => x.MaThongBao);
                table.ForeignKey(
                    name: "FK_ThongBao_NguoiDung",
                    column: x => x.MaNguoiDung,
                    principalTable: "NguoiDung",
                    principalColumn: "MaNguoiDung");
            });

            migrationBuilder.CreateIndex(
                name: "IX_ThongBao_MaNguoiDung",
                table: "ThongBao",
                column: "MaNguoiDung");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ThongBao");
        }
    }
}
