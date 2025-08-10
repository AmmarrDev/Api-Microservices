using Microsoft.EntityFrameworkCore.Migrations;

namespace KEMicroservices.Migrations
{
    public partial class AddTransactionFields : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "accountNumber",
                table: "Transactions",
                type: "nvarchar(13)",
                maxLength: 13,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "customerType",
                table: "Transactions",
                type: "nvarchar(3)",
                maxLength: 3,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ibcCode",
                table: "Transactions",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "menuTree",
                table: "Transactions",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "transactionListId",
                table: "Transactions",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "accountNumber",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "customerType",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "ibcCode",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "menuTree",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "transactionListId",
                table: "Transactions");
        }
    }
}
