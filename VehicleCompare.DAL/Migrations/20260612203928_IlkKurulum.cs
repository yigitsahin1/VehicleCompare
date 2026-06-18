using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VehicleCompare.DAL.Migrations
{
    /// <inheritdoc />
    public partial class IlkKurulum : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AracTurleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellemeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SilinmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Durum = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AracTurleri", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Markalar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LogoUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellemeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SilinmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Durum = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Markalar", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OzellikKategorileri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    GoruntulemeSirasi = table.Column<int>(type: "int", nullable: false),
                    AracTuruId = table.Column<int>(type: "int", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellemeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SilinmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Durum = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OzellikKategorileri", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OzellikKategorileri_AracTurleri_AracTuruId",
                        column: x => x.AracTuruId,
                        principalTable: "AracTurleri",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AracModelleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    MarkaId = table.Column<int>(type: "int", nullable: false),
                    AracTuruId = table.Column<int>(type: "int", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellemeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SilinmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Durum = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AracModelleri", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AracModelleri_AracTurleri_AracTuruId",
                        column: x => x.AracTuruId,
                        principalTable: "AracTurleri",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AracModelleri_Markalar_MarkaId",
                        column: x => x.MarkaId,
                        principalTable: "Markalar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OzellikTanimlari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Birim = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    GoruntulemeSirasi = table.Column<int>(type: "int", nullable: false),
                    DegerTuru = table.Column<int>(type: "int", nullable: false),
                    KarsilastirmaDavranisi = table.Column<int>(type: "int", nullable: false),
                    OzellikKategorisiId = table.Column<int>(type: "int", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellemeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SilinmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Durum = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OzellikTanimlari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OzellikTanimlari_OzellikKategorileri_OzellikKategorisiId",
                        column: x => x.OzellikKategorisiId,
                        principalTable: "OzellikKategorileri",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AracVersiyonlari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    ModelYili = table.Column<int>(type: "int", nullable: false),
                    GorselUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    AracModeliId = table.Column<int>(type: "int", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellemeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SilinmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Durum = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AracVersiyonlari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AracVersiyonlari_AracModelleri_AracModeliId",
                        column: x => x.AracModeliId,
                        principalTable: "AracModelleri",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AracOzellikDegerleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MetinDegeri = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    SayisalDeger = table.Column<decimal>(type: "decimal(18,4)", nullable: true),
                    MantiksalDeger = table.Column<bool>(type: "bit", nullable: true),
                    AracVersiyonuId = table.Column<int>(type: "int", nullable: false),
                    OzellikTanimiId = table.Column<int>(type: "int", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellemeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SilinmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Durum = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AracOzellikDegerleri", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AracOzellikDegerleri_AracVersiyonlari_AracVersiyonuId",
                        column: x => x.AracVersiyonuId,
                        principalTable: "AracVersiyonlari",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AracOzellikDegerleri_OzellikTanimlari_OzellikTanimiId",
                        column: x => x.OzellikTanimiId,
                        principalTable: "OzellikTanimlari",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AracModelleri_AracTuruId",
                table: "AracModelleri",
                column: "AracTuruId");

            migrationBuilder.CreateIndex(
                name: "IX_AracModelleri_MarkaId_AracTuruId_Ad",
                table: "AracModelleri",
                columns: new[] { "MarkaId", "AracTuruId", "Ad" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AracOzellikDegerleri_AracVersiyonuId_OzellikTanimiId",
                table: "AracOzellikDegerleri",
                columns: new[] { "AracVersiyonuId", "OzellikTanimiId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AracOzellikDegerleri_OzellikTanimiId",
                table: "AracOzellikDegerleri",
                column: "OzellikTanimiId");

            migrationBuilder.CreateIndex(
                name: "IX_AracTurleri_Ad",
                table: "AracTurleri",
                column: "Ad",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AracVersiyonlari_AracModeliId_ModelYili_Ad",
                table: "AracVersiyonlari",
                columns: new[] { "AracModeliId", "ModelYili", "Ad" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Markalar_Ad",
                table: "Markalar",
                column: "Ad",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OzellikKategorileri_AracTuruId_Ad",
                table: "OzellikKategorileri",
                columns: new[] { "AracTuruId", "Ad" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OzellikTanimlari_OzellikKategorisiId_Ad",
                table: "OzellikTanimlari",
                columns: new[] { "OzellikKategorisiId", "Ad" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AracOzellikDegerleri");

            migrationBuilder.DropTable(
                name: "AracVersiyonlari");

            migrationBuilder.DropTable(
                name: "OzellikTanimlari");

            migrationBuilder.DropTable(
                name: "AracModelleri");

            migrationBuilder.DropTable(
                name: "OzellikKategorileri");

            migrationBuilder.DropTable(
                name: "Markalar");

            migrationBuilder.DropTable(
                name: "AracTurleri");
        }
    }
}
