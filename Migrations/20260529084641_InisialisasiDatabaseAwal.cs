using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ChessOpeningAPI.Migrations
{
    /// <inheritdoc />
    public partial class InisialisasiDatabaseAwal : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Pemains",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    NamaPemain = table.Column<string>(type: "text", nullable: false),
                    PembukaanPutih = table.Column<string>(type: "text", nullable: false),
                    PembukaanHitam = table.Column<string>(type: "text", nullable: false),
                    GayaBermain = table.Column<string>(type: "text", nullable: false),
                    FotoPemainURL = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pemains", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Pemains");
        }
    }
}
