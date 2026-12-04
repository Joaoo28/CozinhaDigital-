
using CozinhaDigital.Data.Context;
using CozinhaDigital.Models;
using Microsoft.EntityFrameworkCore;

namespace CozinhaDigital.Data.Repositories
{
    public class FavoritoRepository
    {
        private readonly CozinhaDigitalContext _context;

        public FavoritoRepository(CozinhaDigitalContext context)
        {
            _context = context;
        }

        public async Task<List<Favorito>> GetByUtilizadorIdAsync(
            int utilizadorId)
        {
            return await _context.Favoritos
                .AsNoTracking()
                .Where(f => f.UtilizadorId == utilizadorId &&
                            f.Receita != null &&
                            f.Receita.Validada)
                .Include(f => f.Receita)
                    .ThenInclude(r => r!.Categoria)
                .Include(f => f.Receita)
                    .ThenInclude(r => r!.Ingredientes)
                        .ThenInclude(ri => ri.Ingrediente)
                .OrderByDescending(f => f.Id)
                .ToListAsync();
        }

        public async Task<Favorito?> CreateAsync(
            int receitaId,
            int utilizadorId)
        {
            var receitaExiste = await _context.Receitas
                .AnyAsync(r => r.Id == receitaId && r.Validada);

            if (!receitaExiste)
            {
                return null;
            }

            var favoritoExistente = await _context.Favoritos
                .AnyAsync(f =>
                    f.ReceitaId == receitaId &&
                    f.UtilizadorId == utilizadorId);

            if (favoritoExistente)
            {
                throw new InvalidOperationException(
                    "Esta receita já está nos teus favoritos.");
            }

            var favorito = new Favorito
            {
                ReceitaId = receitaId,
                UtilizadorId = utilizadorId
            };

            _context.Favoritos.Add(favorito);

            await _context.SaveChangesAsync();

            return favorito;
        }

        public async Task<bool> DeleteAsync(
            int receitaId,
            int utilizadorId)
        {
            var favorito = await _context.Favoritos
                .FirstOrDefaultAsync(f =>
                    f.ReceitaId == receitaId &&
                    f.UtilizadorId == utilizadorId);

            if (favorito == null)
            {
                return false;
            }

            _context.Favoritos.Remove(favorito);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
