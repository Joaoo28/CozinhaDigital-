
using CozinhaDigital.Models;

namespace CozinhaDigital.Services.Interfaces
{
    public interface IReceitaService
    {
        Task<Receita> CreateAsync(Receita receita, int utilizadorId);

        Task<Receita?> GetByIdAsync(int id);

        Task<List<Receita>> GetAllAsync();

        Task<List<Receita>> GetPendentesAsync();

        Task<bool> ValidarAsync(int id);

        Task<bool> RejeitarAsync(int id);

        Task<bool> UpdateAsync(Receita receita);

        Task<bool> DeleteAsync(int id);

        Task<List<Receita>> PesquisarAsync(
            string? nome,
            int? categoriaId,
            string? dificuldade,
            int? duracaoMaxima,
            string? ingrediente);
    }
}
