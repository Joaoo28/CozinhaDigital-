
using CozinhaDigital.Data.Context;
using CozinhaDigital.Models;
using Microsoft.EntityFrameworkCore;

namespace CozinhaDigital.Data.Repositories
{
    public class CategoriaRepository
    {
        private readonly CozinhaDigitalContext _context;

        public CategoriaRepository(CozinhaDigitalContext context)
        {
            _context = context;
        }

        public async Task<List<Categoria>> GetAllAsync()
        {
            return await _context.Categorias
                .AsNoTracking()
                .OrderBy(c => c.Nome)
                .ToListAsync();
        }

        public async Task<Categoria?> GetByIdAsync(int id)
        {
            return await _context.Categorias
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id);
        }
    }
}
