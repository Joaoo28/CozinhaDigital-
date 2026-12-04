
using CozinhaDigital.Data.Repositories;
using CozinhaDigital.Models;
using CozinhaDigital.Services.Interfaces;

namespace CozinhaDigital.Services.Implementations
{
    public class ReceitaService : IReceitaService
    {
        private readonly ReceitaRepository _receitaRepository;

        public ReceitaService(ReceitaRepository receitaRepository)
        {
            _receitaRepository = receitaRepository;
        }

        public async Task<Receita> CreateAsync(Receita receita, int utilizadorId)
        {
            receita.Id = 0;
            receita.UtilizadorId = utilizadorId;
            receita.Utilizador = null;
            receita.Categoria = null;
            receita.Validada = false;

            return await _receitaRepository.CreateAsync(receita);
        }

        public async Task<Receita?> GetByIdAsync(int id)
        {
            return await _receitaRepository.GetByIdAsync(id);
        }

        public async Task<List<Receita>> GetAllAsync()
        {
            return await _receitaRepository.GetAllAsync();
        }

        public async Task<List<Receita>> GetPendentesAsync()
        {
            return await _receitaRepository.GetPendentesAsync();
        }

        public async Task<bool> ValidarAsync(int id)
        {
            return await _receitaRepository.ValidarAsync(id);
        }

        public async Task<bool> RejeitarAsync(int id)
        {
            return await _receitaRepository.RejeitarAsync(id);
        }

        public async Task<bool> UpdateAsync(Receita receita)
        {
            return await _receitaRepository.UpdateAsync(receita);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _receitaRepository.DeleteAsync(id);
        }

        public async Task<List<Receita>> PesquisarAsync(
            string? nome,
            int? categoriaId,
            string? dificuldade,
            int? duracaoMaxima,
            string? ingrediente)
        {
            return await _receitaRepository.PesquisarAsync(
                nome,
                categoriaId,
                dificuldade,
                duracaoMaxima,
                ingrediente);
        }
    }
}
