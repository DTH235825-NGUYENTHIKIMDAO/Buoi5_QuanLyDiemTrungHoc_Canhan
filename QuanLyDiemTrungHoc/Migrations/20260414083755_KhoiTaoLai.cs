using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLyDiemTrungHoc.Migrations
{
    /// <inheritdoc />
    public partial class KhoiTaoLai : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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
                name: "MonHoc",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenMon = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MonHoc", x => x.ID);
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

            migrationBuilder.CreateTable(
                name: "HocKy",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenHocKy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NamHocID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HocKy", x => x.ID);
                    table.ForeignKey(
                        name: "FK_HocKy_NamHoc_NamHocID",
                        column: x => x.NamHocID,
                        principalTable: "NamHoc",
                        principalColumn: "NamHocID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Lop",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenLop = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    KhoiID = table.Column<int>(type: "int", nullable: false),
                    NamHocID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Lop", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Lop_Khoi_KhoiID",
                        column: x => x.KhoiID,
                        principalTable: "Khoi",
                        principalColumn: "KhoiID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Lop_NamHoc_NamHocID",
                        column: x => x.NamHocID,
                        principalTable: "NamHoc",
                        principalColumn: "NamHocID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HocSinh",
                columns: table => new
                {
                    HocSinhID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HoTen = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NgaySinh = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GioiTinh = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DiaChi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LopID = table.Column<int>(type: "int", nullable: false),
                    TrangThaiHoc = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HocSinh", x => x.HocSinhID);
                    table.ForeignKey(
                        name: "FK_HocSinh_Lop_LopID",
                        column: x => x.LopID,
                        principalTable: "Lop",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Diem",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HocSinhID = table.Column<int>(type: "int", nullable: false),
                    MonHocID = table.Column<int>(type: "int", nullable: false),
                    HocKyID = table.Column<int>(type: "int", nullable: false),
                    DiemMieng = table.Column<double>(type: "float", nullable: false),
                    Diem15p = table.Column<double>(type: "float", nullable: false),
                    Diem1Tiet = table.Column<double>(type: "float", nullable: false),
                    DiemThi = table.Column<double>(type: "float", nullable: false),
                    HocKyID1 = table.Column<int>(type: "int", nullable: true),
                    HocSinhID1 = table.Column<int>(type: "int", nullable: true),
                    MonHocID1 = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Diem", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Diem_HocKy_HocKyID",
                        column: x => x.HocKyID,
                        principalTable: "HocKy",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_Diem_HocKy_HocKyID1",
                        column: x => x.HocKyID1,
                        principalTable: "HocKy",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_Diem_HocSinh_HocSinhID",
                        column: x => x.HocSinhID,
                        principalTable: "HocSinh",
                        principalColumn: "HocSinhID");
                    table.ForeignKey(
                        name: "FK_Diem_HocSinh_HocSinhID1",
                        column: x => x.HocSinhID1,
                        principalTable: "HocSinh",
                        principalColumn: "HocSinhID");
                    table.ForeignKey(
                        name: "FK_Diem_MonHoc_MonHocID",
                        column: x => x.MonHocID,
                        principalTable: "MonHoc",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_Diem_MonHoc_MonHocID1",
                        column: x => x.MonHocID1,
                        principalTable: "MonHoc",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Diem_HocKyID",
                table: "Diem",
                column: "HocKyID");

            migrationBuilder.CreateIndex(
                name: "IX_Diem_HocKyID1",
                table: "Diem",
                column: "HocKyID1");

            migrationBuilder.CreateIndex(
                name: "IX_Diem_HocSinhID",
                table: "Diem",
                column: "HocSinhID");

            migrationBuilder.CreateIndex(
                name: "IX_Diem_HocSinhID1",
                table: "Diem",
                column: "HocSinhID1");

            migrationBuilder.CreateIndex(
                name: "IX_Diem_MonHocID",
                table: "Diem",
                column: "MonHocID");

            migrationBuilder.CreateIndex(
                name: "IX_Diem_MonHocID1",
                table: "Diem",
                column: "MonHocID1");

            migrationBuilder.CreateIndex(
                name: "IX_HocKy_NamHocID",
                table: "HocKy",
                column: "NamHocID");

            migrationBuilder.CreateIndex(
                name: "IX_HocSinh_LopID",
                table: "HocSinh",
                column: "LopID");

            migrationBuilder.CreateIndex(
                name: "IX_Lop_KhoiID",
                table: "Lop",
                column: "KhoiID");

            migrationBuilder.CreateIndex(
                name: "IX_Lop_NamHocID",
                table: "Lop",
                column: "NamHocID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Diem");

            migrationBuilder.DropTable(
                name: "HocKy");

            migrationBuilder.DropTable(
                name: "HocSinh");

            migrationBuilder.DropTable(
                name: "MonHoc");

            migrationBuilder.DropTable(
                name: "Lop");

            migrationBuilder.DropTable(
                name: "Khoi");

            migrationBuilder.DropTable(
                name: "NamHoc");
        }
    }
}
