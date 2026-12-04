
using CozinhaDigital.Models;
using CozinhaDigital.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace CozinhaDigital.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ReceitasController : ControllerBase
    {
        private readonly IReceitaService _receitaService;

        public ReceitasController(IReceitaService receitaService)
        {
            _receitaService = receitaService;
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetReceitas()
        {
            var receitas = await _receitaService.GetAllAsync();
            return Ok(receitas);
        }

        [AllowAnonymous]
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetReceita(int id)
        {
            var receita = await _receitaService.GetByIdAsync(id);

            if (receita == null)
            {
                return NotFound();
            }

            return Ok(receita);
        }

        [HttpPost]
        public async Task<IActionResult> CriarReceita(Receita receita)
        {
            var utilizadorIdTexto = User.FindFirst("sub")?.Value;

            if (!int.TryParse(utilizadorIdTexto, out var utilizadorId)
                || utilizadorId <= 0)
            {
                return Unauthorized();
            }

            var novaReceita = await _receitaService.CreateAsync(
                receita, utilizadorId);

            return StatusCode(StatusCodes.Status201Created, new
            {
                novaReceita.Id,
                novaReceita.Nome,
                novaReceita.Validada,
                Mensagem = "Receita submetida para aprovação."
            });
        }

        [HttpGet("pendentes")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> GetReceitasPendentes()
        {
            var receitas = await _receitaService.GetPendentesAsync();
            return Ok(receitas);
        }

        [HttpPut("{id:int}/validar")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> ValidarReceita(int id)
        {
            var validada = await _receitaService.ValidarAsync(id);

            if (!validada)
            {
                return NotFound();
            }

            return NoContent();
        }

        [HttpPut("{id:int}/rejeitar")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> RejeitarReceita(int id)
        {
            var rejeitada = await _receitaService.RejeitarAsync(id);

            if (!rejeitada)
            {
                return NotFound();
            }

            return NoContent();
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> EditarReceita(
            int id, Receita receita)
        {
            if (id != receita.Id)
            {
                return BadRequest();
            }

            var atualizado = await _receitaService.UpdateAsync(receita);

            if (!atualizado)
            {
                return NotFound();
            }

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> EliminarReceita(int id)
        {
            var eliminado = await _receitaService.DeleteAsync(id);

            if (!eliminado)
            {
                return NotFound();
            }

            return NoContent();
        }

        [AllowAnonymous]
        [HttpGet("pesquisar")]
        public async Task<IActionResult> PesquisarReceitas(
            [FromQuery] string? nome,
            [FromQuery] int? categoriaId,
            [FromQuery] string? dificuldade,
            [FromQuery] int? duracaoMaxima,
            [FromQuery] string? ingrediente)
        {
            var receitas = await _receitaService.PesquisarAsync(
                nome,
                categoriaId,
                dificuldade,
                duracaoMaxima,
                ingrediente);

            return Ok(receitas);
        }
    }
}
