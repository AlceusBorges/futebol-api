using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FootballApi.Migrations
{
    /// <inheritdoc />
    public partial class AddDivisaoToTime : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SalarioMensal",
                table: "Jogadores");

            migrationBuilder.DropColumn(
                name: "ValorMercado",
                table: "Jogadores");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "SalarioMensal",
                table: "Jogadores",
                type: "TEXT",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "ValorMercado",
                table: "Jogadores",
                type: "TEXT",
                nullable: false,
                defaultValue: 0m);
        }
    }
}
