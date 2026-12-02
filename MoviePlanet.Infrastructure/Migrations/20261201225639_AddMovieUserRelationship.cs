using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MoviePlanet.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddMovieUserRelationship : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "Peliculas",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Peliculas_UserId",
                table: "Peliculas",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Peliculas_AspNetUsers_UserId",
                table: "Peliculas",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Peliculas_AspNetUsers_UserId",
                table: "Peliculas");

            migrationBuilder.DropIndex(
                name: "IX_Peliculas_UserId",
                table: "Peliculas");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "Peliculas");
        }
    }
}
