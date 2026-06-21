using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLySinhVien.Migrations
{
    /// <inheritdoc />
    public partial class ThemBangNamHoc : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NamHoc",
                table: "HocKys");

            migrationBuilder.AddColumn<int>(
                name: "NamHocId",
                table: "HocKys",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "NamHocs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NgayBatDau = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayKetThuc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DangMo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NamHocs", x => x.Id);
                });

            
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HocKys_NamHocs_NamHocId",
                table: "HocKys");

            migrationBuilder.DropTable(
                name: "NamHocs");

            migrationBuilder.DropIndex(
                name: "IX_HocKys_NamHocId",
                table: "HocKys");

            migrationBuilder.DropColumn(
                name: "NamHocId",
                table: "HocKys");

            migrationBuilder.AddColumn<string>(
                name: "NamHoc",
                table: "HocKys",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
