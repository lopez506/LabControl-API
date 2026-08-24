using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace LabControl.Api.Migrations
{
    /// <inheritdoc />
    public partial class InicialLabControl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categorias",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categorias", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EstadosEquipo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EstadosEquipo", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Responsables",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Identificacion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PrimerApellido = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SegundoApellido = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Telefono = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Correo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TipoResponsable = table.Column<int>(type: "int", nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Responsables", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Ubicaciones",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ubicaciones", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Equipos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Codigo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NombreEquipo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Marca = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Modelo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Serie = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NumeroActivo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FechaCompra = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ValorEstimado = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    FotoUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Observaciones = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Activo = table.Column<bool>(type: "bit", nullable: false),
                    IdCategoria = table.Column<int>(type: "int", nullable: false),
                    IdUbicacion = table.Column<int>(type: "int", nullable: false),
                    IdEstadoEquipo = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Equipos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Equipos_Categorias_IdCategoria",
                        column: x => x.IdCategoria,
                        principalTable: "Categorias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Equipos_EstadosEquipo_IdEstadoEquipo",
                        column: x => x.IdEstadoEquipo,
                        principalTable: "EstadosEquipo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Equipos_Ubicaciones_IdUbicacion",
                        column: x => x.IdUbicacion,
                        principalTable: "Ubicaciones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Prestamos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdEquipo = table.Column<int>(type: "int", nullable: false),
                    IdResponsable = table.Column<int>(type: "int", nullable: false),
                    FechaPrestamo = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaEsperadaDevolucion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaRealDevolucion = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Observaciones = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UsuarioRegistra = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UsuarioRecibe = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Devuelto = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Prestamos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Prestamos_Equipos_IdEquipo",
                        column: x => x.IdEquipo,
                        principalTable: "Equipos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Prestamos_Responsables_IdResponsable",
                        column: x => x.IdResponsable,
                        principalTable: "Responsables",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Categorias",
                columns: new[] { "Id", "Nombre" },
                values: new object[,]
                {
                    { 1, "Computadoras" },
                    { 2, "Proyectores" },
                    { 3, "Redes" }
                });

            migrationBuilder.InsertData(
                table: "EstadosEquipo",
                columns: new[] { "Id", "Nombre" },
                values: new object[,]
                {
                    { 1, "Disponible" },
                    { 2, "Prestado" },
                    { 3, "Mantenimiento" },
                    { 4, "Dañado" },
                    { 5, "Fuera de servicio" }
                });

            migrationBuilder.InsertData(
                table: "Responsables",
                columns: new[] { "Id", "Activo", "Correo", "Identificacion", "Nombre", "PrimerApellido", "SegundoApellido", "Telefono", "TipoResponsable" },
                values: new object[] { 1, true, "fabian@ejemplo.com", "1-1111-1111", "Fabian", "Estudiante", "Prueba", "8888-8888", 0 });

            migrationBuilder.InsertData(
                table: "Ubicaciones",
                columns: new[] { "Id", "Nombre" },
                values: new object[,]
                {
                    { 1, "Laboratorio 1" },
                    { 2, "Laboratorio 2" },
                    { 3, "Bodega" }
                });

            migrationBuilder.InsertData(
                table: "Equipos",
                columns: new[] { "Id", "Activo", "Codigo", "Descripcion", "FechaCompra", "FotoUrl", "IdCategoria", "IdEstadoEquipo", "IdUbicacion", "Marca", "Modelo", "NombreEquipo", "NumeroActivo", "Observaciones", "Serie", "ValorEstimado" },
                values: new object[] { 1, true, "EQ-001", "Computadora del laboratorio", new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", 1, 1, 1, "Dell", "OptiPlex 7080", "Computadora Dell", "ACT-001", "Equipo en buen estado", "SER-001", 450000m });

            migrationBuilder.CreateIndex(
                name: "IX_Equipos_IdCategoria",
                table: "Equipos",
                column: "IdCategoria");

            migrationBuilder.CreateIndex(
                name: "IX_Equipos_IdEstadoEquipo",
                table: "Equipos",
                column: "IdEstadoEquipo");

            migrationBuilder.CreateIndex(
                name: "IX_Equipos_IdUbicacion",
                table: "Equipos",
                column: "IdUbicacion");

            migrationBuilder.CreateIndex(
                name: "IX_Prestamos_IdEquipo",
                table: "Prestamos",
                column: "IdEquipo");

            migrationBuilder.CreateIndex(
                name: "IX_Prestamos_IdResponsable",
                table: "Prestamos",
                column: "IdResponsable");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Prestamos");

            migrationBuilder.DropTable(
                name: "Equipos");

            migrationBuilder.DropTable(
                name: "Responsables");

            migrationBuilder.DropTable(
                name: "Categorias");

            migrationBuilder.DropTable(
                name: "EstadosEquipo");

            migrationBuilder.DropTable(
                name: "Ubicaciones");
        }
    }
}
