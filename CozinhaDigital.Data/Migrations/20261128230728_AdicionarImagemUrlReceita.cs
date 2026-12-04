using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CozinhaDigital.Data.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarImagemUrlReceita : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImagemUrl",
                table: "Receitas",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImagemUrl",
                table: "Receitas");
        }
    }
}
