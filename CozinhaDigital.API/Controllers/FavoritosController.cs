
using CozinhaDigital.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace CozinhaDigital.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class FavoritosController : ControllerBase
    {
        private readonly IFavoritoService _favoritoService;

        public FavoritosController(
            IFavoritoService favoritoService)
        {
            _favoritoService = favoritoService;
        }

        [HttpGet]
        public async Task<IActionResult> ListarFavoritos()
        {
            var utilizadorIdTexto = User.FindFirst("sub")?.Value;

            if (!int.TryParse(utilizadorIdTexto, out var utilizadorId)
                || utilizadorId <= 0)
            {
                return Unauthorized();
            }

            var favoritos =
                await _favoritoService.ListarPorUtilizadorAsync(utilizadorId);
            foreach (var favorito in favoritos)
            {
                Console.WriteLine($"Receita: {favorito.Receita?.Nome}");
                Console.WriteLine($"Imagem: {favorito.Receita?.ImagemUrl}");
            }

            return Ok(favoritos.Select(f => new
            {
                f.Id,
                f.ReceitaId,
                Receita = f.Receita == null ? null : new
                {
                    f.Receita.Id,
                    f.Receita.Nome,
                    f.Receita.Descricao,
                    f.Receita.ImagemUrl,
                    f.Receita.Dificuldade,
                    f.Receita.DuracaoMinutos,
                    Categoria = f.Receita.Categoria?.Nome
                }
            }));
        }

        [HttpPost("{receitaId:int}")]
        public async Task<IActionResult> AdicionarFavorito(int receitaId)
        {
            var utilizadorIdTexto = User.FindFirst("sub")?.Value;

            if (!int.TryParse(utilizadorIdTexto, out var utilizadorId)
                || utilizadorId <= 0)
            {
                return Unauthorized();
            }

            try
            {
                var favorito = await _favoritoService.AdicionarAsync(
                    receitaId,
                    utilizadorId);

                if (favorito == null)
                {
                    return NotFound(new
                    {
                        mensagem = "Receita não encontrada ou não aprovada."
                    });
                }

                return StatusCode(StatusCodes.Status201Created, new
                {
                    favorito.Id,
                    favorito.ReceitaId,
                    favorito.UtilizadorId,
                    mensagem = "Receita adicionada aos favoritos."
                });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { mensagem = ex.Message });
            }
        }

        [HttpDelete("{receitaId:int}")]
        public async Task<IActionResult> RemoverFavorito(int receitaId)
        {
            var utilizadorIdTexto = User.FindFirst("sub")?.Value;

            if (!int.TryParse(utilizadorIdTexto, out var utilizadorId)
                || utilizadorId <= 0)
            {
                return Unauthorized();
            }

            var removido = await _favoritoService.RemoverAsync(
                receitaId,
                utilizadorId);

            if (!removido)
            {
                return NotFound(new
                {
                    mensagem = "Esta receita não está nos teus favoritos."
                });
            }

            return NoContent();
        }
    }
}
