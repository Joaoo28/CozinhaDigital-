using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CozinhaDigital.Data.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarBloqueioUtilizador : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Bloqueado",
                table: "Utilizadores",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Bloqueado",
                table: "Utilizadores");
        }
    }
}
