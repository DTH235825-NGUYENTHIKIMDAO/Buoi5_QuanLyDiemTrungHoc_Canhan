using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLyDiemTrungHoc.Migrations
{
    /// <inheritdoc />
    public partial class Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Khoi",
                table: "Lop",
                newName: "KhoiID");

            migrationBuilder.AddColumn<int>(
                name: "NamHocID",
                table: "HocKy",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Khoi",
                columns: table => new
                {
                    KhoiID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenKhoi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GiaTri = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Khoi", x => x.KhoiID);
                });

            migrationBuilder.CreateTable(
                name: "NamHoc",
                columns: table => new
                {
                    NamHocID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenNamHoc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TrangThai = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NamHoc", x => x.NamHocID);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Lop_KhoiID",
                table: "Lop",
                column: "KhoiID");

            migrationBuilder.CreateIndex(
                name: "IX_Lop_NamHocID",
                table: "Lop",
                column: "NamHocID");

            migrationBuilder.CreateIndex(
                name: "IX_HocKy_NamHocID",
                table: "HocKy",
                column: "NamHocID");

            migrationBuilder.AddForeignKey(
                name: "FK_HocKy_NamHoc_NamHocID",
                table: "HocKy",
                column: "NamHocID",
                principalTable: "NamHoc",
                principalColumn: "NamHocID");

            migrationBuilder.AddForeignKey(
                name: "FK_Lop_Khoi_KhoiID",
                table: "Lop",
                column: "KhoiID",
                principalTable: "Khoi",
                principalColumn: "KhoiID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Lop_NamHoc_NamHocID",
                table: "Lop",
                column: "NamHocID",
                principalTable: "NamHoc",
                principalColumn: "NamHocID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HocKy_NamHoc_NamHocID",
                table: "HocKy");

            migrationBuilder.DropForeignKey(
                name: "FK_Lop_Khoi_KhoiID",
                table: "Lop");

            migrationBuilder.DropForeignKey(
                name: "FK_Lop_NamHoc_NamHocID",
                table: "Lop");

            migrationBuilder.DropTable(
                name: "Khoi");

            migrationBuilder.DropTable(
                name: "NamHoc");

            migrationBuilder.DropIndex(
                name: "IX_Lop_KhoiID",
                table: "Lop");

            migrationBuilder.DropIndex(
                name: "IX_Lop_NamHocID",
                table: "Lop");

            migrationBuilder.DropIndex(
                name: "IX_HocKy_NamHocID",
                table: "HocKy");

            migrationBuilder.DropColumn(
                name: "NamHocID",
                table: "HocKy");

            migrationBuilder.RenameColumn(
                name: "KhoiID",
                table: "Lop",
                newName: "Khoi");
        }
    }
}
