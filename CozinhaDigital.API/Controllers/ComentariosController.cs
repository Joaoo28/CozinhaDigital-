
using CozinhaDigital.API.DTOs;
using CozinhaDigital.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace CozinhaDigital.API.Controllers
{
    [ApiController]
    [Route("api/receitas/{receitaId:int}/comentarios")]
    public class ComentariosController : ControllerBase
    {
        private readonly IComentarioService _comentarioService;

        public ComentariosController(IComentarioService comentarioService)
        {
            _comentarioService = comentarioService;
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> ListarComentarios(int receitaId)
        {
            var comentarios =
                await _comentarioService.ListarPorReceitaAsync(receitaId);

            return Ok(comentarios.Select(c => new
            {
                c.Id,
                c.Texto,
                c.DataCriacao,
                c.ReceitaId,
                Utilizador = c.Utilizador == null ? null : new
                {
                    c.Utilizador.Id,
                    c.Utilizador.Nome
                }
            }));
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CriarComentario(
            int receitaId,
            [FromBody] CriarComentarioDto dados)
        {
            var utilizadorIdTexto = User.FindFirst("sub")?.Value;

            if (!int.TryParse(utilizadorIdTexto, out var utilizadorId)
                || utilizadorId <= 0)
            {
                return Unauthorized();
            }

            try
            {
                var comentario = await _comentarioService.CriarAsync(
                    receitaId,
                    utilizadorId,
                    dados.Texto);

                if (comentario == null)
                {
                    return NotFound(new
                    {
                        mensagem = "Receita não encontrada ou não aprovada."
                    });
                }

                return StatusCode(StatusCodes.Status201Created, new
                {
                    comentario.Id,
                    comentario.Texto,
                    comentario.DataCriacao,
                    comentario.ReceitaId,
                    comentario.UtilizadorId
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }

        [Authorize(Roles = "Administrador")]
        [HttpGet("~/api/comentarios")]
        public async Task<IActionResult> ListarTodosComentarios()
        {
            var comentarios = await _comentarioService.ListarTodosAsync();

            return Ok(comentarios.Select(c => new
            {
                c.Id,
                c.Texto,
                c.DataCriacao,
                c.ReceitaId,
                Receita = c.Receita == null ? null : new
                {
                    c.Receita.Id,
                    c.Receita.Nome
                },
                Utilizador = c.Utilizador == null ? null : new
                {
                    c.Utilizador.Id,
                    c.Utilizador.Nome,
                    c.Utilizador.Email,
                    c.Utilizador.Bloqueado
                }
            }));
        }

        [Authorize(Roles = "Administrador")]
        [HttpDelete("~/api/comentarios/{id:int}")]
        public async Task<IActionResult> EliminarComentario(int id)
        {
            var eliminado = await _comentarioService.EliminarAsync(id);

            if (!eliminado)
            {
                return NotFound(new
                {
                    mensagem = "Comentário não encontrado."
                });
            }

            return NoContent();
        }
    }
}
