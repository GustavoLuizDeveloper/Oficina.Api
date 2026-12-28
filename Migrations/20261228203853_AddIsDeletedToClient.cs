using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Oficina.Api.Migrations;

/// <inheritdoc />
public partial class _20261228203853_AddIsDeletedToClient : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<bool>(
            name: "isDelete",
            table: "Clients",
            type: "boolean",
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "isDelete",
            table: "Clients");
    }
}
