using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace i4twins.Infrastructure.Persistance.Migrations;

/// <inheritdoc />
public partial class _20270101084350_init : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "ProcessingJobs",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                FilePath = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Ts = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                TotalLines = table.Column<int>(type: "int", nullable: false),
                Parsed = table.Column<int>(type: "int", nullable: false),
                Stored = table.Column<int>(type: "int", nullable: false),
                Duplicates = table.Column<int>(type: "int", nullable: false),
                Invalid = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ProcessingJobs", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "SensorDatas",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                JobId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                DeviceId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Metric = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Ts = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                Value = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                Seq = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SensorDatas", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_SensorDatas_DeviceId_Metric_Ts_Seq",
            table: "SensorDatas",
            columns: new[] { "DeviceId", "Metric", "Ts", "Seq" },
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "ProcessingJobs");

        migrationBuilder.DropTable(
            name: "SensorDatas");
    }
}
