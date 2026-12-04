
using CozinhaDigital.API.DTOs;
using CozinhaDigital.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace CozinhaDigital.API.Controllers
{
    [ApiController]
    [Route("api/receitas/{receitaId:int}/avaliacoes")]
    public class AvaliacoesController : ControllerBase
    {
        private readonly IAvaliacaoService _avaliacaoService;

        public AvaliacoesController(
            IAvaliacaoService avaliacaoService)
        {
            _avaliacaoService = avaliacaoService;
        }

        // Qualquer pessoa pode consultar as avaliações
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> ListarAvaliacoes(int receitaId)
        {
            var avaliacoes =
                await _avaliacaoService.ListarPorReceitaAsync(receitaId);

            return Ok(avaliacoes.Select(a => new
            {
                a.Id,
                a.Classificacao,
                a.ReceitaId,
                Utilizador = a.Utilizador == null ? null : new
                {
                    a.Utilizador.Id,
                    a.Utilizador.Nome
                }
            }));
        }

        // Apenas utilizadores autenticados podem avaliar
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CriarAvaliacao(
            int receitaId,
            [FromBody] CriarAvaliacaoDto dados)
        {
            var utilizadorIdTexto = User.FindFirst("sub")?.Value;

            if (!int.TryParse(utilizadorIdTexto, out var utilizadorId)
                || utilizadorId <= 0)
            {
                return Unauthorized();
            }

            try
            {
                var avaliacao = await _avaliacaoService.CriarAsync(
                    receitaId,
                    utilizadorId,
                    dados.Classificacao);

                if (avaliacao == null)
                {
                    return NotFound(new
                    {
                        mensagem = "Receita não encontrada ou não aprovada."
                    });
                }

                return StatusCode(StatusCodes.Status201Created, new
                {
                    avaliacao.Id,
                    avaliacao.Classificacao,
                    avaliacao.ReceitaId,
                    avaliacao.UtilizadorId
                });
            }
            catch (ArgumentOutOfRangeException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { mensagem = ex.Message });
            }
        }
    }
}
