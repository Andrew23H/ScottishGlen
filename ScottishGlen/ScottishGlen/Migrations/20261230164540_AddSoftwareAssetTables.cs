using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ScottishGlen.Migrations
{
    /// <inheritdoc />
    public partial class AddSoftwareAssetTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CMP307_ScottishGlenSoftwareAssets",
                columns: table => new
                {
                    SoftwareAssetId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    OSName = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Version = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Manufacturer = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CMP307_ScottishGlenSoftwareAssets", x => x.SoftwareAssetId);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "CMP307_ScottishGlenAssetSoftwareLinks",
                columns: table => new
                {
                    AssetId = table.Column<int>(type: "int", nullable: false),
                    SoftwareAssetId = table.Column<int>(type: "int", nullable: false),
                    LinkDate = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CMP307_ScottishGlenAssetSoftwareLinks", x => new { x.AssetId, x.SoftwareAssetId });
                    table.ForeignKey(
                        name: "FK_CMP307_ScottishGlenAssetSoftwareLinks_CMP307_ScottishGlenAss~",
                        column: x => x.AssetId,
                        principalTable: "CMP307_ScottishGlenAssets",
                        principalColumn: "AssetId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CMP307_ScottishGlenAssetSoftwareLinks_CMP307_ScottishGlenSof~",
                        column: x => x.SoftwareAssetId,
                        principalTable: "CMP307_ScottishGlenSoftwareAssets",
                        principalColumn: "SoftwareAssetId",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_CMP307_ScottishGlenAssetSoftwareLinks_SoftwareAssetId",
                table: "CMP307_ScottishGlenAssetSoftwareLinks",
                column: "SoftwareAssetId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CMP307_ScottishGlenAssetSoftwareLinks");

            migrationBuilder.DropTable(
                name: "CMP307_ScottishGlenSoftwareAssets");
        }
    }
}
