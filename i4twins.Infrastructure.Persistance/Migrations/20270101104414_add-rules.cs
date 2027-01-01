using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace i4twins.Infrastructure.Persistance.Migrations;

/// <inheritdoc />
public partial class _20270101104414_addrules : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Rules",
            columns: table => new
            {
                Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                DeviceId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Metric = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Operator = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Threshold = table.Column<double>(type: "float", nullable: true),
                DurationSeconds = table.Column<int>(type: "int", nullable: true),
                Enabled = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Rules", x => x.Id);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Rules");
    }
}
