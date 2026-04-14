using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLyDiemTrungHoc.Migrations
{
    /// <inheritdoc />
    public partial class AddMissingColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Khoi",
                table: "Lop",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "NamHocID",
                table: "Lop",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Khoi",
                table: "Lop");

            migrationBuilder.DropColumn(
                name: "NamHocID",
                table: "Lop");
        }
    }
}
