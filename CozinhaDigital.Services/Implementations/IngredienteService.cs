
using CozinhaDigital.Data.Repositories;
using CozinhaDigital.Models;
using CozinhaDigital.Services.Interfaces;

namespace CozinhaDigital.Services.Implementations
{
    public class IngredienteService : IIngredienteService
    {
        private readonly IngredienteRepository _ingredienteRepository;

        public IngredienteService(
            IngredienteRepository ingredienteRepository)
        {
            _ingredienteRepository = ingredienteRepository;
        }

        public async Task<List<Ingrediente>> GetAllAsync()
        {
            return await _ingredienteRepository.GetAllAsync();
        }

        public async Task<Ingrediente?> GetByIdAsync(int id)
        {
            return await _ingredienteRepository.GetByIdAsync(id);
        }

        public async Task<Ingrediente> CreateAsync(
            Ingrediente ingrediente)
        {
            return await _ingredienteRepository.CreateAsync(ingrediente);
        }

        public async Task<bool> UpdateAsync(Ingrediente ingrediente)
        {
            return await _ingredienteRepository.UpdateAsync(ingrediente);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _ingredienteRepository.DeleteAsync(id);
        }
    }
}
