using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TranMinhHieu_231230780_de01.Migrations
{
    /// <inheritdoc />
    public partial class v1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tmhComputer",
                columns: table => new
                {
                    tmhID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    tmhComName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    tmhComPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    tmhComImage = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    tmhComStatus = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tmhComputer", x => x.tmhID);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tmhComputer");
        }
    }
}
