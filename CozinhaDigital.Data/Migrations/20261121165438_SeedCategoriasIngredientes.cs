    using Microsoft.EntityFrameworkCore.Migrations;

    #nullable disable

    #pragma warning disable CA1814 

    namespace CozinhaDigital.Data.Migrations
    {

        public partial class SeedCategoriasIngredientes : Migration
        {

            protected override void Up(MigrationBuilder migrationBuilder)
            {
                migrationBuilder.AlterColumn<decimal>(
                    name: "Quantidade",
                    table: "ReceitasIngredientes",
                    type: "decimal(18,3)",
                    precision: 18,
                    scale: 3,
                    nullable: false,
                    oldClrType: typeof(decimal),
                    oldType: "decimal(18,2)");

                migrationBuilder.InsertData(
                    table: "Categorias",
                    columns: new[] { "Id", "Descricao", "Nome" },
                    values: new object[] { 1, "Receitas de sobremesas e doces", "Sobremesas" });

                migrationBuilder.InsertData(
                    table: "Ingredientes",
                    columns: new[] { "Id", "Nome", "UnidadeMedida" },
                    values: new object[,]
                    {
                        { 1, "Farinha", "g" },
                        { 2, "Açúcar", "g" },
                        { 3, "Ovos", "unidade" },
                        { 4, "Chocolate", "g" }
                    });
            }

            protected override void Down(MigrationBuilder migrationBuilder)
            {
                migrationBuilder.DeleteData(
                    table: "Categorias",
                    keyColumn: "Id",
                    keyValue: 1);

                migrationBuilder.DeleteData(
                    table: "Ingredientes",
                    keyColumn: "Id",
                    keyValue: 1);

                migrationBuilder.DeleteData(
                    table: "Ingredientes",
                    keyColumn: "Id",
                    keyValue: 2);

                migrationBuilder.DeleteData(
                    table: "Ingredientes",
                    keyColumn: "Id",
                    keyValue: 3);

                migrationBuilder.DeleteData(
                    table: "Ingredientes",
                    keyColumn: "Id",
                    keyValue: 4);

                migrationBuilder.AlterColumn<decimal>(
                    name: "Quantidade",
                    table: "ReceitasIngredientes",
                    type: "decimal(18,2)",
                    nullable: false,
                    oldClrType: typeof(decimal),
                    oldType: "decimal(18,3)",
                    oldPrecision: 18,
                    oldScale: 3);
            }
        }
    }
