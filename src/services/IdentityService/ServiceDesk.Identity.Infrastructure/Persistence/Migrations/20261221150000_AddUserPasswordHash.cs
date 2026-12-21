using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceDesk.Identity.Infrastructure.Persistence.Migrations;

public partial class AddUserPasswordHash : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "password_hash",
            table: "users",
            type: "text",
            nullable: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "password_hash",
            table: "users");
    }
}
