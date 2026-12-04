
using CozinhaDigital.Models;

namespace CozinhaDigital.Services.Interfaces
{
    public interface ICategoriaService
    {
        Task<List<Categoria>> GetAllAsync();

        Task<Categoria?> GetByIdAsync(int id);
    }
}
