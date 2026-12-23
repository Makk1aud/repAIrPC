using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RepairPC.DataAccess.Migrations;

/// <inheritdoc />
public partial class _20261223080837_StoreRequestStatusAsText : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            ALTER TABLE "RepairPC"."Requests" ALTER COLUMN "Status" DROP DEFAULT;
            ALTER TABLE "RepairPC"."Requests" ALTER COLUMN "Status" TYPE varchar(32)
                USING CASE "Status"
                    WHEN 0 THEN 'Pending'
                    WHEN 1 THEN 'Processing'
                    WHEN 2 THEN 'Completed'
                    WHEN 3 THEN 'Failed'
                END;
            ALTER TABLE "RepairPC"."Requests" ALTER COLUMN "Status" SET DEFAULT 'Pending';
            """);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            ALTER TABLE "RepairPC"."Requests" ALTER COLUMN "Status" DROP DEFAULT;
            ALTER TABLE "RepairPC"."Requests" ALTER COLUMN "Status" TYPE integer
                USING CASE "Status"
                    WHEN 'Pending' THEN 0
                    WHEN 'Processing' THEN 1
                    WHEN 'Completed' THEN 2
                    WHEN 'Failed' THEN 3
                END;
            ALTER TABLE "RepairPC"."Requests" ALTER COLUMN "Status" SET DEFAULT 0;
            """);
    }
}
