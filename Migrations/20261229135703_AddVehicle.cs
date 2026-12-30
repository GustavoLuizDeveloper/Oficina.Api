using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Oficina.Api.Migrations;

/// <inheritdoc />
public partial class _20261229135703_AddVehicle : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<bool>(
            name: "isDelete",
            table: "Clients",
            type: "boolean",
            nullable: false,
            defaultValue: false,
            oldClrType: typeof(bool),
            oldType: "boolean",
            oldNullable: true);

        migrationBuilder.CreateTable(
            name: "Vehicle",
            columns: table => new
            {
                Id = table.Column<string>(type: "text", nullable: false),
                Plate = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                Year = table.Column<string>(type: "text", nullable: false),
                Model = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                Brand = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                ClientId = table.Column<int>(type: "integer", nullable: false),
                IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Vehicle", x => x.Id);
                table.ForeignKey(
                    name: "FK_Vehicle_Clients_ClientId",
                    column: x => x.ClientId,
                    principalTable: "Clients",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Vehicle_ClientId",
            table: "Vehicle",
            column: "ClientId");

        migrationBuilder.CreateIndex(
            name: "IX_Vehicle_Plate",
            table: "Vehicle",
            column: "Plate",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Vehicle");

        migrationBuilder.AlterColumn<bool>(
            name: "isDelete",
            table: "Clients",
            type: "boolean",
            nullable: true,
            oldClrType: typeof(bool),
            oldType: "boolean");
    }
}
