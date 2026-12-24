using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RepairPC.DataAccess.Migrations;

/// <inheritdoc />
public partial class _20261223080222_AddRequestStatusAndAnswerDate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<DateTime>(
            name: "AnswerDate",
            schema: "RepairPC",
            table: "Requests",
            type: "timestamp with time zone",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "Status",
            schema: "RepairPC",
            table: "Requests",
            type: "integer",
            nullable: false,
            defaultValue: 0);

        // Existing answers have no recorded timestamp. Status 2 is Completed.
        migrationBuilder.Sql("""
            UPDATE "RepairPC"."Requests"
            SET "Status" = 2
            WHERE "AnswerBody" ~ '[^[:space:]]';
            """);

        migrationBuilder.CreateIndex(
            name: "IX_Requests_Status_CreationDate",
            schema: "RepairPC",
            table: "Requests",
            columns: new[] { "Status", "CreationDate" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_Requests_Status_CreationDate",
            schema: "RepairPC",
            table: "Requests");

        migrationBuilder.DropColumn(
            name: "AnswerDate",
            schema: "RepairPC",
            table: "Requests");

        migrationBuilder.DropColumn(
            name: "Status",
            schema: "RepairPC",
            table: "Requests");
    }
}
