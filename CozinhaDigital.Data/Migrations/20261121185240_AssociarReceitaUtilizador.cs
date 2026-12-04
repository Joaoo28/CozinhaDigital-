using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CozinhaDigital.Data.Migrations
{
    /// <inheritdoc />
    public partial class AssociarReceitaUtilizador : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "UtilizadorId",
                table: "Receitas",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Receitas_UtilizadorId",
                table: "Receitas",
                column: "UtilizadorId");

            migrationBuilder.AddForeignKey(
                name: "FK_Receitas_Utilizadores_UtilizadorId",
                table: "Receitas",
                column: "UtilizadorId",
                principalTable: "Utilizadores",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }


        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Receitas_Utilizadores_UtilizadorId",
                table: "Receitas");

            migrationBuilder.DropIndex(
                name: "IX_Receitas_UtilizadorId",
                table: "Receitas");

            migrationBuilder.DropColumn(
                name: "UtilizadorId",
                table: "Receitas");
        }
    }
}
