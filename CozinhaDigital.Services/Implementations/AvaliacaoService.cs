
using CozinhaDigital.Data.Repositories;
using CozinhaDigital.Models;
using CozinhaDigital.Services.Interfaces;

namespace CozinhaDigital.Services.Implementations
{
    public class AvaliacaoService : IAvaliacaoService
    {
        private readonly AvaliacaoRepository _avaliacaoRepository;

        public AvaliacaoService(
            AvaliacaoRepository avaliacaoRepository)
        {
            _avaliacaoRepository = avaliacaoRepository;
        }

        public async Task<List<Avaliacao>> ListarPorReceitaAsync(
            int receitaId)
        {
            return await _avaliacaoRepository
                .GetByReceitaIdAsync(receitaId);
        }

        public async Task<Avaliacao?> CriarAsync(
            int receitaId,
            int utilizadorId,
            int classificacao)
        {
            return await _avaliacaoRepository.CreateAsync(
                receitaId,
                utilizadorId,
                classificacao);
        }
    }
}
