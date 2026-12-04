
using CozinhaDigital.Data.Context;
using CozinhaDigital.Models;
using Microsoft.EntityFrameworkCore;

namespace CozinhaDigital.Data.Repositories
{
    public class IngredienteRepository
    {
        private readonly CozinhaDigitalContext _context;

        public IngredienteRepository(CozinhaDigitalContext context)
        {
            _context = context;
        }


        public async Task<List<Ingrediente>> GetAllAsync()
        {
            return await _context.Ingredientes
                .AsNoTracking()
                .OrderBy(i => i.Nome)
                .ToListAsync();
        }

        public async Task<Ingrediente?> GetByIdAsync(int id)
        {
            return await _context.Ingredientes
                .FirstOrDefaultAsync(i => i.Id == id);
        }

        public async Task<Ingrediente> CreateAsync(
            Ingrediente ingrediente)
        {
            ingrediente.Id = 0;
            ingrediente.Nome = ingrediente.Nome.Trim();
            ingrediente.UnidadeMedida =
                ingrediente.UnidadeMedida.Trim();

            _context.Ingredientes.Add(ingrediente);

            await _context.SaveChangesAsync();

            return ingrediente;
        }

        public async Task<bool> UpdateAsync(
            Ingrediente ingrediente)
        {
            var existente = await _context.Ingredientes
                .FirstOrDefaultAsync(i => i.Id == ingrediente.Id);

            if (existente == null)
            {
                return false;
            }

            existente.Nome = ingrediente.Nome.Trim();
            existente.UnidadeMedida =
                ingrediente.UnidadeMedida.Trim();

            await _context.SaveChangesAsync();

            return true;
        }


        public async Task<bool> DeleteAsync(int id)
        {
            var ingrediente = await _context.Ingredientes
                .FirstOrDefaultAsync(i => i.Id == id);

            if (ingrediente == null)
            {
                return false;
            }

            bool estaEmUso = await _context.ReceitasIngredientes
                .AnyAsync(ri => ri.IngredienteId == id);

            if (estaEmUso)
            {
                throw new InvalidOperationException(
                    "Não é possível eliminar este ingrediente porque está associado a receitas.");
            }

            _context.Ingredientes.Remove(ingrediente);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
