using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Mangako.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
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
                    Nombre = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ColorHex = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Icono = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    EsActiva = table.Column<bool>(type: "bit", nullable: false),
                    Orden = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categorias", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Usuarios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NombreUsuario = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    AvatarUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    FechaRegistro = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EsActivo = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuarios", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Publicaciones",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Titulo = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Contenido = table.Column<string>(type: "nvarchar(max)", maxLength: 5000, nullable: false),
                    TipoPublicacion = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Calificacion = table.Column<int>(type: "int", nullable: false),
                    ImagenUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaActualizacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AutorNombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    EsDestacado = table.Column<bool>(type: "bit", nullable: false),
                    Vistas = table.Column<int>(type: "int", nullable: false),
                    CategoriaId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Publicaciones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Publicaciones_Categorias_CategoriaId",
                        column: x => x.CategoriaId,
                        principalTable: "Categorias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Comentarios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Contenido = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    AutorNombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PublicacionId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Comentarios", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Comentarios_Publicaciones_PublicacionId",
                        column: x => x.PublicacionId,
                        principalTable: "Publicaciones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Categorias",
                columns: new[] { "Id", "ColorHex", "Descripcion", "EsActiva", "Icono", "Nombre", "Orden" },
                values: new object[,]
                {
                    { 1, "#F06292", "Anime y manga orientado a público joven masculino", true, "⚔️", "Shonen", 1 },
                    { 2, "#3F51B5", "Contenido maduro para adultos", true, "🎭", "Seinen", 2 },
                    { 3, "#EC407A", "Historias románticas y drama", true, "💕", "Shojo", 3 },
                    { 4, "#AB47BC", "Mundos paralelos y fantasía", true, "🌍", "Isekai", 4 },
                    { 5, "#66BB6A", "Historias cotidianas y realistas", true, "☕", "Slice of Life", 5 },
                    { 6, "#78909C", "Robots gigantes y batallas", true, "🤖", "Mecha", 6 },
                    { 7, "#FF7043", "Competición y superación", true, "⚽", "Deportes", 7 },
                    { 8, "#424242", "Suspenso y horror", true, "👻", "Terror", 8 }
                });

            migrationBuilder.InsertData(
                table: "Publicaciones",
                columns: new[] { "Id", "AutorNombre", "Calificacion", "CategoriaId", "Contenido", "EsDestacado", "FechaActualizacion", "FechaCreacion", "ImagenUrl", "TipoPublicacion", "Titulo", "Vistas" },
                values: new object[,]
                {
                    { 1, "Brook", 10, 1, "Una obra maestra que cierra con broche de oro. La animación de MAPPA es espectacular y la historia llega a su conclusión épica.", true, new DateTime(2024, 11, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 11, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "/img/ataque.jpg", "Anime", "Attack on Titan - Final Season", 0 },
                    { 2, "Usuario Demo", 9, 2, "Fujimoto nunca decepciona. Los giros argumentales siguen siendo impredecibles y la acción está mejor que nunca.", false, new DateTime(2024, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "/img/chainsaw.jpg", "Manga", "Chainsaw Man - Volumen 14", 0 },
                    { 3, "Desconocido", 10, 5, "Una historia hermosa sobre el paso del tiempo y la inmortalidad. Animación impecable y banda sonora emotiva.", true, new DateTime(2024, 11, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2024, 11, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "/img/frieren.jpg", "Anime", "Frieren: Beyond Journey's End", 0 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Comentarios_PublicacionId",
                table: "Comentarios",
                column: "PublicacionId");

            migrationBuilder.CreateIndex(
                name: "IX_Publicaciones_CategoriaId",
                table: "Publicaciones",
                column: "CategoriaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Comentarios");

            migrationBuilder.DropTable(
                name: "Usuarios");

            migrationBuilder.DropTable(
                name: "Publicaciones");

            migrationBuilder.DropTable(
                name: "Categorias");
        }
    }
}
