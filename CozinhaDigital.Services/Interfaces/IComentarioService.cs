
using CozinhaDigital.Models;

namespace CozinhaDigital.Services.Interfaces
{
    public interface IComentarioService
    {
        Task<List<Comentario>> ListarPorReceitaAsync(int receitaId);

        Task<List<Comentario>> ListarTodosAsync();

        Task<Comentario?> CriarAsync(
            int receitaId,
            int utilizadorId,
            string texto);

        Task<bool> EliminarAsync(int id);
    }
}
