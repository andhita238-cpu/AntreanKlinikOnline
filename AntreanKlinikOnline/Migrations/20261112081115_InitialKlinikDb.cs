using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AntreanKlinikOnline.Migrations
{
    /// <inheritdoc />
    public partial class InitialKlinikDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Pasiens",
                columns: table => new
                {
                    NoRekamMedis = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    NamaPasien = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NoHp = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Alamat = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pasiens", x => x.NoRekamMedis);
                });

            migrationBuilder.CreateTable(
                name: "Polis",
                columns: table => new
                {
                    KodePoli = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    NamaPoli = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LokasiRuangan = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Polis", x => x.KodePoli);
                });

            migrationBuilder.CreateTable(
                name: "Dokters",
                columns: table => new
                {
                    IdDokter = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    NamaDokter = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Spesialisasi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    KodePoli = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Dokters", x => x.IdDokter);
                    table.ForeignKey(
                        name: "FK_Dokters_Polis_KodePoli",
                        column: x => x.KodePoli,
                        principalTable: "Polis",
                        principalColumn: "KodePoli");
                });

            migrationBuilder.CreateTable(
                name: "Antreans",
                columns: table => new
                {
                    IdAntrean = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NoAntrean = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TanggalPeriksa = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NoRekamMedis = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    IdDokter = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Antreans", x => x.IdAntrean);
                    table.ForeignKey(
                        name: "FK_Antreans_Dokters_IdDokter",
                        column: x => x.IdDokter,
                        principalTable: "Dokters",
                        principalColumn: "IdDokter",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Antreans_Pasiens_NoRekamMedis",
                        column: x => x.NoRekamMedis,
                        principalTable: "Pasiens",
                        principalColumn: "NoRekamMedis",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Antreans_IdDokter",
                table: "Antreans",
                column: "IdDokter");

            migrationBuilder.CreateIndex(
                name: "IX_Antreans_NoRekamMedis",
                table: "Antreans",
                column: "NoRekamMedis");

            migrationBuilder.CreateIndex(
                name: "IX_Dokters_KodePoli",
                table: "Dokters",
                column: "KodePoli");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Antreans");

            migrationBuilder.DropTable(
                name: "Dokters");

            migrationBuilder.DropTable(
                name: "Pasiens");

            migrationBuilder.DropTable(
                name: "Polis");
        }
    }
}
