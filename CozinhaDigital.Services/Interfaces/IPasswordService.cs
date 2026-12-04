using CozinhaDigital.Models;

namespace CozinhaDigital.Services.Interfaces
{
    public interface IPasswordService
    {
        string HashPassword(Utilizador utilizador, string password);

        bool VerifyPassword(Utilizador utilizador, string password);
    }
}