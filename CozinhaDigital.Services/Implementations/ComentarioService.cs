
using CozinhaDigital.Data.Repositories;
using CozinhaDigital.Models;
using CozinhaDigital.Services.Interfaces;

namespace CozinhaDigital.Services.Implementations
{
    public class ComentarioService : IComentarioService
    {
        private readonly ComentarioRepository _comentarioRepository;

        public ComentarioService(
            ComentarioRepository comentarioRepository)
        {
            _comentarioRepository = comentarioRepository;
        }

        public async Task<List<Comentario>> ListarPorReceitaAsync(int receitaId)
        {
            return await _comentarioRepository.GetByReceitaIdAsync(receitaId);
        }

        public async Task<List<Comentario>> ListarTodosAsync()
        {
            return await _comentarioRepository.GetAllAsync();
        }

        public async Task<Comentario?> CriarAsync(
            int receitaId,
            int utilizadorId,
            string texto)
        {
            return await _comentarioRepository.CreateAsync(
                receitaId,
                utilizadorId,
                texto);
        }

        public async Task<bool> EliminarAsync(int id)
        {
            return await _comentarioRepository.DeleteAsync(id);
        }
    }
}
