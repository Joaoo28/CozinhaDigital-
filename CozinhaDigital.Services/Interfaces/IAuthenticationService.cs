
using CozinhaDigital.Models;

namespace CozinhaDigital.Services.Interfaces
{
    public interface IAuthenticationService
    {
        Task<Utilizador> RegistarAsync(
            string nome,
            string email,
            string password);

        Task<Utilizador?> LoginAsync(
            string email,
            string password);

        Task<List<Utilizador>> ListarUtilizadoresAsync();

        Task<bool> DefinirBloqueioAsync(
            int id,
            bool bloqueado);

        Task<Utilizador?> ObterPorIdAsync(int id);

        Task<Utilizador?> AtualizarPerfilAsync(
            int id,
            string nome,
            string email);

        Task<bool> AlterarPasswordAsync(
            int id,
            string passwordAtual,
            string novaPassword);
    }
}
