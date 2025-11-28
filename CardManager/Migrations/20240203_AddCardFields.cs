using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CardManager.Migrations
{
    public partial class AddCardFields : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SubType",
                table: "Cards",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Power",
                table: "Cards",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Value",
                table: "Cards",
                type: "REAL",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Quantity",
                table: "Cards",
                type: "INTEGER",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(name: "SubType", table: "Cards");
            migrationBuilder.DropColumn(name: "Power", table: "Cards");
            migrationBuilder.DropColumn(name: "Value", table: "Cards");
            migrationBuilder.DropColumn(name: "Quantity", table: "Cards");
        }
    }
}