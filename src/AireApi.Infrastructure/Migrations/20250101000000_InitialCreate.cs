using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AireApi.Infrastructure.Migrations;

public partial class InitialCreate : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "sensores_calidad_aire",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                Ubicacion = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                TipoGas = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Estado = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false, defaultValue: "activo")
                    .Annotation("MySql:CharSet", "utf8mb4")
            },
            constraints: table => table.PrimaryKey("PK_sensores_calidad_aire", x => x.Id))
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "lecturas_aire",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                SensorId = table.Column<int>(type: "int", nullable: false),
                PM2_5 = table.Column<double>(type: "double", nullable: false),
                PM10 = table.Column<double>(type: "double", nullable: false),
                CO2 = table.Column<double>(type: "double", nullable: false),
                FechaHora = table.Column<DateTime>(type: "datetime(6)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_lecturas_aire", x => x.Id);
                table.ForeignKey(
                    name: "fk_lectura_sensor",
                    column: x => x.SensorId,
                    principalTable: "sensores_calidad_aire",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "alertas_aire",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                SensorId = table.Column<int>(type: "int", nullable: false),
                Nivel = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Mensaje = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                FechaHora = table.Column<DateTime>(type: "datetime(6)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_alertas_aire", x => x.Id);
                table.ForeignKey(
                    name: "fk_alerta_sensor",
                    column: x => x.SensorId,
                    principalTable: "sensores_calidad_aire",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateIndex(
            name: "idx_lecturas_sensor_fecha",
            table: "lecturas_aire",
            columns: new[] { "SensorId", "FechaHora" });

        migrationBuilder.CreateIndex(
            name: "idx_alertas_sensor_fecha",
            table: "alertas_aire",
            columns: new[] { "SensorId", "FechaHora" });
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "alertas_aire");
        migrationBuilder.DropTable(name: "lecturas_aire");
        migrationBuilder.DropTable(name: "sensores_calidad_aire");
    }
}
