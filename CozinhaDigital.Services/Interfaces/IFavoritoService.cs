
using CozinhaDigital.Models;

namespace CozinhaDigital.Services.Interfaces
{
    public interface IFavoritoService
    {
        Task<List<Favorito>> ListarPorUtilizadorAsync(int utilizadorId);

        Task<Favorito?> AdicionarAsync(
            int receitaId,
            int utilizadorId);

        Task<bool> RemoverAsync(
            int receitaId,
            int utilizadorId);
    }
}
