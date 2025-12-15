using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TalentoPlus.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreateV2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Cargos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Codigo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Nombre = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Descripcion = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    SalarioBase = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    SalarioMaximo = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreadoPor = table.Column<string>(type: "text", nullable: true),
                    FechaModificacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModificadoPor = table.Column<string>(type: "text", nullable: true),
                    EstaActivo = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cargos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "NivelesEducativos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Codigo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Nombre = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Descripcion = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    FechaCreacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreadoPor = table.Column<string>(type: "text", nullable: true),
                    FechaModificacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModificadoPor = table.Column<string>(type: "text", nullable: true),
                    EstaActivo = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NivelesEducativos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Departamentos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Codigo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Nombre = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Descripcion = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    JefeId = table.Column<int>(type: "integer", nullable: true),
                    FechaCreacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreadoPor = table.Column<string>(type: "text", nullable: true),
                    FechaModificacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModificadoPor = table.Column<string>(type: "text", nullable: true),
                    EstaActivo = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Departamentos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Empleados",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    NumeroDocumento = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    TipoDocumento = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    Nombres = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Apellidos = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    FechaNacimiento = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Genero = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    Email = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Telefono = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    Direccion = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    CodigoEmpleado = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    FechaIngreso = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Salario = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    TipoContrato = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    DepartamentoId = table.Column<int>(type: "integer", nullable: false),
                    CargoId = table.Column<int>(type: "integer", nullable: false),
                    NivelEducativoId = table.Column<int>(type: "integer", nullable: false),
                    Estado = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    PerfilProfesional = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    Habilidades = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Experiencia = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    PasswordHash = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    PasswordSalt = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Activo = table.Column<bool>(type: "boolean", nullable: false),
                    FechaActivacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UsuarioCreacion = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    FechaTerminacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    FechaCreacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreadoPor = table.Column<string>(type: "text", nullable: true),
                    FechaModificacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModificadoPor = table.Column<string>(type: "text", nullable: true),
                    EstaActivo = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Empleados", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Empleados_Cargos_CargoId",
                        column: x => x.CargoId,
                        principalTable: "Cargos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Empleados_Departamentos_DepartamentoId",
                        column: x => x.DepartamentoId,
                        principalTable: "Departamentos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Empleados_NivelesEducativos_NivelEducativoId",
                        column: x => x.NivelEducativoId,
                        principalTable: "NivelesEducativos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Cargos",
                columns: new[] { "Id", "Codigo", "CreadoPor", "Descripcion", "EstaActivo", "FechaCreacion", "FechaModificacion", "ModificadoPor", "Nombre", "SalarioBase", "SalarioMaximo" },
                values: new object[,]
                {
                    { 1, "GER", "System", "Responsable de la dirección general", true, new DateTime(2025, 12, 9, 14, 23, 19, 256, DateTimeKind.Utc).AddTicks(934), null, null, "Gerente General", 8000000m, 15000000m },
                    { 2, "DIR", "System", "Director de Departamento", true, new DateTime(2025, 12, 9, 14, 23, 19, 256, DateTimeKind.Utc).AddTicks(937), null, null, "Director", 6000000m, 10000000m },
                    { 3, "ANA", "System", "Analista Especializado", true, new DateTime(2025, 12, 9, 14, 23, 19, 256, DateTimeKind.Utc).AddTicks(938), null, null, "Analista", 3500000m, 6000000m },
                    { 4, "DEV", "System", "Desarrollador de Software", true, new DateTime(2025, 12, 9, 14, 23, 19, 256, DateTimeKind.Utc).AddTicks(940), null, null, "Desarrollador", 3000000m, 5500000m },
                    { 5, "AUX", "System", "Auxiliar Administrativo", true, new DateTime(2025, 12, 9, 14, 23, 19, 256, DateTimeKind.Utc).AddTicks(942), null, null, "Auxiliar", 1500000m, 2500000m }
                });

            migrationBuilder.InsertData(
                table: "Departamentos",
                columns: new[] { "Id", "Codigo", "CreadoPor", "Descripcion", "EstaActivo", "FechaCreacion", "FechaModificacion", "JefeId", "ModificadoPor", "Nombre" },
                values: new object[,]
                {
                    { 1, "TEC", "System", "Departamento de Tecnología e Innovación", true, new DateTime(2025, 12, 9, 14, 23, 19, 256, DateTimeKind.Utc).AddTicks(807), null, null, null, "Tecnología" },
                    { 2, "ADM", "System", "Departamento Administrativo y Financiero", true, new DateTime(2025, 12, 9, 14, 23, 19, 256, DateTimeKind.Utc).AddTicks(809), null, null, null, "Administración" },
                    { 3, "RH", "System", "Gestión del Talento Humano", true, new DateTime(2025, 12, 9, 14, 23, 19, 256, DateTimeKind.Utc).AddTicks(811), null, null, null, "Recursos Humanos" },
                    { 4, "VEN", "System", "Departamento Comercial y Ventas", true, new DateTime(2025, 12, 9, 14, 23, 19, 256, DateTimeKind.Utc).AddTicks(812), null, null, null, "Ventas" },
                    { 5, "OPE", "System", "Operaciones y Logística", true, new DateTime(2025, 12, 9, 14, 23, 19, 256, DateTimeKind.Utc).AddTicks(813), null, null, null, "Operaciones" }
                });

            migrationBuilder.InsertData(
                table: "NivelesEducativos",
                columns: new[] { "Id", "Codigo", "CreadoPor", "Descripcion", "EstaActivo", "FechaCreacion", "FechaModificacion", "ModificadoPor", "Nombre" },
                values: new object[,]
                {
                    { 1, "BACH", "System", "Educación Media Completa", true, new DateTime(2025, 12, 9, 14, 23, 19, 256, DateTimeKind.Utc).AddTicks(961), null, null, "Bachiller" },
                    { 2, "TEC", "System", "Técnico Profesional", true, new DateTime(2025, 12, 9, 14, 23, 19, 256, DateTimeKind.Utc).AddTicks(963), null, null, "Técnico" },
                    { 3, "TECN", "System", "Tecnólogo", true, new DateTime(2025, 12, 9, 14, 23, 19, 256, DateTimeKind.Utc).AddTicks(964), null, null, "Tecnólogo" },
                    { 4, "PROF", "System", "Profesional Universitario", true, new DateTime(2025, 12, 9, 14, 23, 19, 256, DateTimeKind.Utc).AddTicks(965), null, null, "Profesional" },
                    { 5, "ESP", "System", "Especialista", true, new DateTime(2025, 12, 9, 14, 23, 19, 256, DateTimeKind.Utc).AddTicks(966), null, null, "Especialización" },
                    { 6, "MAG", "System", "Magíster", true, new DateTime(2025, 12, 9, 14, 23, 19, 256, DateTimeKind.Utc).AddTicks(967), null, null, "Maestría" },
                    { 7, "DOC", "System", "Doctor", true, new DateTime(2025, 12, 9, 14, 23, 19, 256, DateTimeKind.Utc).AddTicks(969), null, null, "Doctorado" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Cargos_Codigo",
                table: "Cargos",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Departamentos_Codigo",
                table: "Departamentos",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Departamentos_JefeId",
                table: "Departamentos",
                column: "JefeId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Empleados_CargoId",
                table: "Empleados",
                column: "CargoId");

            migrationBuilder.CreateIndex(
                name: "IX_Empleados_CodigoEmpleado",
                table: "Empleados",
                column: "CodigoEmpleado",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Empleados_DepartamentoId",
                table: "Empleados",
                column: "DepartamentoId");

            migrationBuilder.CreateIndex(
                name: "IX_Empleados_Email",
                table: "Empleados",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Empleados_NivelEducativoId",
                table: "Empleados",
                column: "NivelEducativoId");

            migrationBuilder.CreateIndex(
                name: "IX_Empleados_NumeroDocumento",
                table: "Empleados",
                column: "NumeroDocumento",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_NivelesEducativos_Codigo",
                table: "NivelesEducativos",
                column: "Codigo",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Departamentos_Empleados_JefeId",
                table: "Departamentos",
                column: "JefeId",
                principalTable: "Empleados",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Departamentos_Empleados_JefeId",
                table: "Departamentos");

            migrationBuilder.DropTable(
                name: "Empleados");

            migrationBuilder.DropTable(
                name: "Cargos");

            migrationBuilder.DropTable(
                name: "Departamentos");

            migrationBuilder.DropTable(
                name: "NivelesEducativos");
        }
    }
}
