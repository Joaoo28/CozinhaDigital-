using CozinhaDigital.Models;
using CozinhaDigital.Services.Dtos;

namespace CozinhaDigital.Services.Interfaces
{
    public interface ITokenService
    {
        TokenDto GenerateToken(Utilizador utilizador);
    }
}