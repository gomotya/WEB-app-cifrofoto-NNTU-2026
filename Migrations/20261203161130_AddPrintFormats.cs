using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cifrofoto.Coursework.Migrations
{
    public partial class AddPrintFormats : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PrintFormats",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    WidthMm = table.Column<int>(type: "INTEGER", nullable: false),
                    HeightMm = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PrintFormats", x => x.Id);
                    table.CheckConstraint("CK_PrintFormats_PositiveDimensions", "WidthMm > 0 AND HeightMm > 0");
                });

            migrationBuilder.InsertData(
                table: "PrintFormats",
                columns: new[] { "Id", "HeightMm", "WidthMm" },
                values: new object[] { 1, 45, 35 });

            migrationBuilder.CreateIndex(
                name: "IX_PrintFormats_WidthMm_HeightMm",
                table: "PrintFormats",
                columns: new[] { "WidthMm", "HeightMm" },
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PrintFormats");
        }
    }
}
