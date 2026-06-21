using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLySinhVien.Migrations
{
    /// <inheritdoc />
    public partial class ThemBangLichHoc : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SinhViens_NguoiDungs_NguoiDungId",
                table: "SinhViens");

            migrationBuilder.CreateTable(
                name: "LichHocs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LopHocPhanId = table.Column<int>(type: "int", nullable: false),
                    Thu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TietBatDau = table.Column<int>(type: "int", nullable: false),
                    TietKetThuc = table.Column<int>(type: "int", nullable: false),
                    PhongHoc = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NgayHoc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LichHocs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LichHocs_LopHocPhans_LopHocPhanId",
                        column: x => x.LopHocPhanId,
                        principalTable: "LopHocPhans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LichHocs_LopHocPhanId",
                table: "LichHocs",
                column: "LopHocPhanId");

            migrationBuilder.AddForeignKey(
                name: "FK_SinhViens_NguoiDungs_NguoiDungId",
                table: "SinhViens",
                column: "NguoiDungId",
                principalTable: "NguoiDungs",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SinhViens_NguoiDungs_NguoiDungId",
                table: "SinhViens");

            migrationBuilder.DropTable(
                name: "LichHocs");

            migrationBuilder.AddForeignKey(
                name: "FK_SinhViens_NguoiDungs_NguoiDungId",
                table: "SinhViens",
                column: "NguoiDungId",
                principalTable: "NguoiDungs",
                principalColumn: "Id");
        }
    }
}
