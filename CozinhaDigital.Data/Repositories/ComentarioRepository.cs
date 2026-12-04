
using CozinhaDigital.Data.Context;
using CozinhaDigital.Models;
using Microsoft.EntityFrameworkCore;

namespace CozinhaDigital.Data.Repositories
{
    public class ComentarioRepository
    {
        private readonly CozinhaDigitalContext _context;

        public ComentarioRepository(CozinhaDigitalContext context)
        {
            _context = context;
        }

        public async Task<List<Comentario>> GetByReceitaIdAsync(int receitaId)
        {
            return await _context.Comentarios
                .AsNoTracking()
                .Where(c => c.ReceitaId == receitaId &&
                            c.Receita != null &&
                            c.Receita.Validada)
                .Include(c => c.Utilizador)
                .OrderByDescending(c => c.DataCriacao)
                .ToListAsync();
        }

        public async Task<List<Comentario>> GetAllAsync()
        {
            return await _context.Comentarios
                .AsNoTracking()
                .Include(c => c.Utilizador)
                .Include(c => c.Receita)
                .OrderByDescending(c => c.DataCriacao)
                .ToListAsync();
        }

        public async Task<Comentario?> CreateAsync(
            int receitaId,
            int utilizadorId,
            string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
            {
                throw new ArgumentException(
                    "O comentário não pode estar vazio.");
            }

            var receitaExiste = await _context.Receitas
                .AnyAsync(r => r.Id == receitaId && r.Validada);

            if (!receitaExiste)
            {
                return null;
            }

            var comentario = new Comentario
            {
                Texto = texto.Trim(),
                DataCriacao = DateTime.UtcNow,
                ReceitaId = receitaId,
                UtilizadorId = utilizadorId
            };

            _context.Comentarios.Add(comentario);
            await _context.SaveChangesAsync();

            return comentario;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var comentario = await _context.Comentarios
                .FindAsync(id);

            if (comentario == null)
            {
                return false;
            }

            _context.Comentarios.Remove(comentario);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
