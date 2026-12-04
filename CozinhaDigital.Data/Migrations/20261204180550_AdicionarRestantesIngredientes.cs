
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CozinhaDigital.Data.Migrations
{
    public partial class AdicionarRestantesIngredientes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                SET IDENTITY_INSERT [dbo].[Ingredientes] ON;

                INSERT INTO [dbo].[Ingredientes] ([Id], [Nome], [UnidadeMedida])
                SELECT novos.[Id], novos.[Nome], novos.[UnidadeMedida]
                FROM (VALUES
                    (6, N'Laranja', N'Unidade'),
                    (7, N'Limão', N'Unidade'),
                    (8, N'Maçã', N'Unidade'),
                    (9, N'Banana', N'Unidade'),
                    (10, N'Morango', N'Grama'),
                    (11, N'Pera', N'Unidade'),
                    (12, N'Ananás', N'Unidade'),
                    (13, N'Coco ralado', N'Grama'),
                    (14, N'Leite', N'Mililitro'),
                    (15, N'Manteiga', N'Grama'),
                    (16, N'Margarina', N'Grama'),
                    (17, N'Natas', N'Mililitro'),
                    (18, N'Iogurte natural', N'Unidade'),
                    (19, N'Queijo ralado', N'Grama'),
                    (20, N'Queijo creme', N'Grama'),
                    (21, N'Leite condensado', N'Grama'),
                    (22, N'Fermento em pó', N'Grama'),
                    (23, N'Fermento de padeiro', N'Grama'),
                    (24, N'Maizena', N'Grama'),
                    (25, N'Pão ralado', N'Grama'),
                    (26, N'Bolacha Maria', N'Grama'),
                    (27, N'Massa folhada', N'Unidade'),
                    (28, N'Massa quebrada', N'Unidade'),
                    (29, N'Essência de baunilha', N'Mililitro'),
                    (30, N'Sal', N'Grama'),
                    (31, N'Pimenta', N'Grama'),
                    (32, N'Canela', N'Grama'),
                    (33, N'Orégãos', N'Grama'),
                    (34, N'Salsa', N'Grama'),
                    (35, N'Louro', N'Folha'),
                    (36, N'Colorau', N'Grama'),
                    (37, N'Noz-moscada', N'Grama'),
                    (38, N'Cebola', N'Unidade'),
                    (39, N'Alho', N'Unidade'),
                    (40, N'Tomate', N'Unidade'),
                    (41, N'Cenoura', N'Unidade'),
                    (42, N'Batata', N'Grama'),
                    (43, N'Courgette', N'Unidade'),
                    (44, N'Pimento', N'Unidade'),
                    (45, N'Brócolos', N'Grama'),
                    (46, N'Espinafres', N'Grama'),
                    (47, N'Alface', N'Unidade'),
                    (48, N'Frango', N'Grama'),
                    (49, N'Carne de vaca', N'Grama'),
                    (50, N'Carne picada', N'Grama'),
                    (51, N'Carne de porco', N'Grama'),
                    (52, N'Fiambre', N'Grama'),
                    (53, N'Bacon', N'Grama'),
                    (54, N'Atum', N'Grama'),
                    (55, N'Pescada', N'Grama'),
                    (56, N'Salmão', N'Grama'),
                    (57, N'Camarão', N'Grama'),
                    (58, N'Arroz', N'Grama'),
                    (59, N'Massa', N'Grama'),
                    (60, N'Esparguete', N'Grama'),
                    (61, N'Azeite', N'Mililitro'),
                    (62, N'Óleo', N'Mililitro'),
                    (63, N'Vinagre', N'Mililitro'),
                    (64, N'Polpa de tomate', N'Grama'),
                    (65, N'Feijão', N'Grama'),
                    (66, N'Grão-de-bico', N'Grama'),
                    (67, N'Lentilhas', N'Grama'),
                    (68, N'Mel', N'Grama'),
                    (69, N'Açúcar em pó', N'Grama')
                ) AS novos ([Id], [Nome], [UnidadeMedida])
                WHERE NOT EXISTS (
                    SELECT 1
                    FROM [dbo].[Ingredientes] existentes
                    WHERE existentes.[Id] = novos.[Id]
                );

                SET IDENTITY_INSERT [dbo].[Ingredientes] OFF;
                """);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
        }
    }
}
