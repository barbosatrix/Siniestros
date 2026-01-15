using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Siniestros.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Siniestros",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    FechaHoraEvento = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Departamento = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Ciudad = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Tipo = table.Column<int>(type: "INTEGER", nullable: false),
                    VehiculosInvolucrados = table.Column<int>(type: "INTEGER", nullable: false),
                    NumeroVictimas = table.Column<int>(type: "INTEGER", nullable: false),
                    Descripcion = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Siniestros", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Siniestros_Ciudad",
                table: "Siniestros",
                column: "Ciudad");

            migrationBuilder.CreateIndex(
                name: "IX_Siniestros_Departamento",
                table: "Siniestros",
                column: "Departamento");

            migrationBuilder.CreateIndex(
                name: "IX_Siniestros_FechaHoraEvento",
                table: "Siniestros",
                column: "FechaHoraEvento");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Siniestros");
        }
    }
}
