
using CozinhaDigital.Models;
using CozinhaDigital.Services.Implementations;

namespace CozinhaDigital.Tests
{
    public class PasswordServiceTests
    {
        private readonly PasswordService _passwordService = new();

        [Fact]
        public void HashPassword_DeveGerarHash()
        {
            var utilizador = new Utilizador();
            var password = "Teste12345";

            var hash = _passwordService.HashPassword(utilizador, password);

            Assert.NotNull(hash);
            Assert.NotEmpty(hash);
            Assert.NotEqual(password, hash);
        }

        [Fact]
        public void VerifyPassword_DeveAceitarPasswordCorreta()
        {
            var utilizador = new Utilizador();
            var password = "Teste12345";

            utilizador.PasswordHash = _passwordService.HashPassword(utilizador, password);

            var resultado = _passwordService.VerifyPassword(utilizador, password);

            Assert.True(resultado);
        }

        [Fact]
        public void VerifyPassword_DeveRejeitarPasswordIncorreta()
        {
            var utilizador = new Utilizador();

            utilizador.PasswordHash = _passwordService.HashPassword(
                utilizador,
                "Teste12345"
            );

            var resultado = _passwordService.VerifyPassword(
                utilizador,
                "PasswordErrada"
            );

            Assert.False(resultado);
        }

        [Fact]
        public void VerifyPassword_DeveRejeitarHashVazio()
        {
            var utilizador = new Utilizador
            {
                PasswordHash = ""
            };

            var resultado = _passwordService.VerifyPassword(
                utilizador,
                "Teste12345"
            );

            Assert.False(resultado);
        }
    }
}
