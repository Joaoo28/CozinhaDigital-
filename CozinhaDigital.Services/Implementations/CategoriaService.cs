
using CozinhaDigital.Data.Repositories;
using CozinhaDigital.Models;
using CozinhaDigital.Services.Interfaces;

namespace CozinhaDigital.Services.Implementations
{
    public class CategoriaService : ICategoriaService
    {
        private readonly CategoriaRepository _categoriaRepository;

        public CategoriaService(CategoriaRepository categoriaRepository)
        {
            _categoriaRepository = categoriaRepository;
        }

        public async Task<List<Categoria>> GetAllAsync()
        {
            return await _categoriaRepository.GetAllAsync();
        }

        public async Task<Categoria?> GetByIdAsync(int id)
        {
            return await _categoriaRepository.GetByIdAsync(id);
        }
    }
}
