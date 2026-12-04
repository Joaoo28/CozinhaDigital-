using CozinhaDigital.Models;
using CozinhaDigital.Services.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace CozinhaDigital.Services.Implementations
{
    public class PasswordService : IPasswordService
    {
        private readonly PasswordHasher<Utilizador> _hasher = new();

        public string HashPassword(Utilizador utilizador, string password)
        {
            return _hasher.HashPassword(utilizador, password);
        }

        public bool VerifyPassword(Utilizador utilizador, string password)
        {
            if (string.IsNullOrWhiteSpace(utilizador.PasswordHash))
            {
                return false;
            }

            var resultado = _hasher.VerifyHashedPassword(
                utilizador,
                utilizador.PasswordHash,
                password);

            return resultado != PasswordVerificationResult.Failed;
        }
    }
}