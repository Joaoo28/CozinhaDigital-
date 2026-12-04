
using CozinhaDigital.Models;

namespace CozinhaDigital.Services.Interfaces
{
    public interface IAvaliacaoService
    {
        Task<List<Avaliacao>> ListarPorReceitaAsync(int receitaId);

        Task<Avaliacao?> CriarAsync(
            int receitaId,
            int utilizadorId,
            int classificacao);
    }
}
