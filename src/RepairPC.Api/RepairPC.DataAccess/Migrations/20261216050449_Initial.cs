using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RepairPC.DataAccess.Migrations;

/// <inheritdoc />
public partial class _20261216050449_Initial : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "RepairPC");

        migrationBuilder.CreateTable(
            name: "Requests",
            schema: "RepairPC",
            columns: table => new
            {
                RequestId = table.Column<Guid>(type: "uuid", nullable: false),
                CreationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                QuestionBody = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                AnswerBody = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                SetupId = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Requests", x => x.RequestId);
            });

        migrationBuilder.CreateTable(
            name: "Setups",
            schema: "RepairPC",
            columns: table => new
            {
                SetupId = table.Column<Guid>(type: "uuid", nullable: false),
                GpuName = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                CpuName = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Setups", x => x.SetupId);
                table.ForeignKey(
                    name: "FK_Setups_Requests_SetupId",
                    column: x => x.SetupId,
                    principalSchema: "RepairPC",
                    principalTable: "Requests",
                    principalColumn: "RequestId",
                    onDelete: ReferentialAction.Cascade);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Setups",
            schema: "RepairPC");

        migrationBuilder.DropTable(
            name: "Requests",
            schema: "RepairPC");
    }
}
