using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLySinhVien.Migrations
{
    /// <inheritdoc />
    public partial class ThemDaXoa : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "DaXoa",
                table: "SinhViens",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "DaXoa",
                table: "Lops",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "DaXoa",
                table: "HocPhans",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "DaXoa",
                table: "GiangViens",
                type: "bit",
                nullable: false,
                defaultValue: false);

           
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GiangViens_NguoiDungs_NguoiDungId",
                table: "GiangViens");

            migrationBuilder.DropIndex(
                name: "IX_GiangViens_NguoiDungId",
                table: "GiangViens");

            migrationBuilder.DropColumn(
                name: "DaXoa",
                table: "SinhViens");

            migrationBuilder.DropColumn(
                name: "DaXoa",
                table: "Lops");

            migrationBuilder.DropColumn(
                name: "DaXoa",
                table: "HocPhans");

            migrationBuilder.DropColumn(
                name: "DaXoa",
                table: "GiangViens");

            migrationBuilder.DropColumn(
                name: "NguoiDungId",
                table: "GiangViens");
        }
    }
}
