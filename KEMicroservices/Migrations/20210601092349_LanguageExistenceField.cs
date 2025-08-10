using Microsoft.EntityFrameworkCore.Migrations;

namespace KEMicroservices.Migrations
{
    public partial class LanguageExistenceField : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "existence",
                table: "Language",
                type: "nvarchar(3)",
                maxLength: 3,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "existence",
                table: "Language");
        }
    }
}
