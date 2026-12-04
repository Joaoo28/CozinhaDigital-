
using CozinhaDigital.Data.Context;
using CozinhaDigital.Models;
using Microsoft.EntityFrameworkCore;

namespace CozinhaDigital.Data.Repositories
{
    public class ReceitaRepository
    {
        private readonly CozinhaDigitalContext _context;

        public ReceitaRepository(CozinhaDigitalContext context)
        {
            _context = context;
        }

        public async Task<Receita> CreateAsync(Receita receita)
        {
            foreach (var ingrediente in receita.Ingredientes)
            {
                ingrediente.Ingrediente = null;
            }

            _context.Receitas.Add(receita);

            await _context.SaveChangesAsync();

            return receita;
        }

        public async Task<Receita?> GetByIdAsync(int id)
        {
            return await _context.Receitas
                .Where(r => r.Validada)
                .Include(r => r.Categoria)
                .Include(r => r.Ingredientes)
                    .ThenInclude(ri => ri.Ingrediente)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<List<Receita>> GetAllAsync()
        {
            return await _context.Receitas
                .Where(r => r.Validada)
                .Include(r => r.Categoria)
                .Include(r => r.Ingredientes)
                    .ThenInclude(ri => ri.Ingrediente)
                .ToListAsync();
        }

        public async Task<bool> UpdateAsync(Receita receita)
        {
            var receitaExistente = await _context.Receitas
                .Include(r => r.Ingredientes)
                .FirstOrDefaultAsync(r => r.Id == receita.Id);

            if (receitaExistente == null)
            {
                return false;
            }

            receitaExistente.Nome = receita.Nome;
            receitaExistente.Descricao = receita.Descricao;
            receitaExistente.ModoPreparacao = receita.ModoPreparacao;
            receitaExistente.Dificuldade = receita.Dificuldade;
            receitaExistente.DuracaoMinutos = receita.DuracaoMinutos;
            receitaExistente.CategoriaId = receita.CategoriaId;

            if (receita.ImagemUrl != null)
            {
                receitaExistente.ImagemUrl = receita.ImagemUrl;
            }

            _context.ReceitasIngredientes.RemoveRange(
                receitaExistente.Ingredientes);

            receitaExistente.Ingredientes = receita.Ingredientes
                .Select(ri => new ReceitaIngrediente
                {
                    IngredienteId = ri.IngredienteId,
                    Quantidade = ri.Quantidade,
                    Unidade = ri.Unidade
                })
                .ToList();

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var receita = await _context.Receitas
                .FirstOrDefaultAsync(r => r.Id == id);

            if (receita == null)
            {
                return false;
            }

            _context.Receitas.Remove(receita);

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<List<Receita>> GetPendentesAsync()
        {
            return await _context.Receitas
                .Where(r => !r.Validada)
                .Include(r => r.Categoria)
                .Include(r => r.Ingredientes)
                    .ThenInclude(ri => ri.Ingrediente)
                .ToListAsync();
        }

        public async Task<bool> ValidarAsync(int id)
        {
            var receita = await _context.Receitas
                .FirstOrDefaultAsync(r => r.Id == id && !r.Validada);

            if (receita == null)
            {
                return false;
            }

            receita.Validada = true;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> RejeitarAsync(int id)
        {
            var receita = await _context.Receitas
                .FirstOrDefaultAsync(r => r.Id == id && !r.Validada);

            if (receita == null)
            {
                return false;
            }

            _context.Receitas.Remove(receita);

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<List<Receita>> PesquisarAsync(
            string? nome,
            int? categoriaId,
            string? dificuldade,
            int? duracaoMaxima,
            string? ingrediente)
        {
            var query = _context.Receitas
                .Where(r => r.Validada)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(nome))
            {
                var nomePesquisa = nome.Trim();

                query = query.Where(r =>
                    r.Nome.Contains(nomePesquisa));
            }

            if (categoriaId.HasValue && categoriaId.Value > 0)
            {
                query = query.Where(r =>
                    r.CategoriaId == categoriaId.Value);
            }

            if (!string.IsNullOrWhiteSpace(dificuldade))
            {
                var dificuldadePesquisa = dificuldade.Trim();

                query = query.Where(r =>
                    r.Dificuldade.Contains(dificuldadePesquisa));
            }

            if (duracaoMaxima.HasValue && duracaoMaxima.Value > 0)
            {
                query = query.Where(r =>
                    r.DuracaoMinutos <= duracaoMaxima.Value);
            }

            if (!string.IsNullOrWhiteSpace(ingrediente))
            {
                var ingredientePesquisa = ingrediente.Trim();

                query = query.Where(r =>
                    r.Ingredientes.Any(ri =>
                        ri.Ingrediente != null &&
                        ri.Ingrediente.Nome.Contains(ingredientePesquisa)));
            }

            return await query
                .Include(r => r.Categoria)
                .Include(r => r.Ingredientes)
                    .ThenInclude(ri => ri.Ingrediente)
                .OrderBy(r => r.Nome)
                .ToListAsync();
        }
    }
}
