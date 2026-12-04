
using CozinhaDigital.Models;

namespace CozinhaDigital.Services.Interfaces
{
    public interface IIngredienteService
    {
        Task<List<Ingrediente>> GetAllAsync();

        Task<Ingrediente?> GetByIdAsync(int id);

        Task<Ingrediente> CreateAsync(Ingrediente ingrediente);

        Task<bool> UpdateAsync(Ingrediente ingrediente);

        Task<bool> DeleteAsync(int id);
    }
}
