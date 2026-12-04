
using CozinhaDigital.Data.Repositories;
using CozinhaDigital.Models;
using CozinhaDigital.Services.Interfaces;

namespace CozinhaDigital.Services.Implementations
{
    public class FavoritoService : IFavoritoService
    {
        private readonly FavoritoRepository _favoritoRepository;

        public FavoritoService(FavoritoRepository favoritoRepository)
        {
            _favoritoRepository = favoritoRepository;
        }

        public async Task<List<Favorito>> ListarPorUtilizadorAsync(
            int utilizadorId)
        {
            return await _favoritoRepository
                .GetByUtilizadorIdAsync(utilizadorId);
        }

        public async Task<Favorito?> AdicionarAsync(
            int receitaId,
            int utilizadorId)
        {
            return await _favoritoRepository.CreateAsync(
                receitaId,
                utilizadorId);
        }

        public async Task<bool> RemoverAsync(
            int receitaId,
            int utilizadorId)
        {
            return await _favoritoRepository.DeleteAsync(
                receitaId,
                utilizadorId);
        }
    }
}
