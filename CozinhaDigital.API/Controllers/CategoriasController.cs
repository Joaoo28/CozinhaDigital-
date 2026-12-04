
using CozinhaDigital.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace CozinhaDigital.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriasController : ControllerBase
    {
        private readonly ICategoriaService _categoriaService;

        public CategoriasController(ICategoriaService categoriaService)
        {
            _categoriaService = categoriaService;
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> ListarCategorias()
        {
            var categorias = await _categoriaService.GetAllAsync();

            return Ok(categorias.Select(c => new
            {
                c.Id,
                c.Nome,
                c.Descricao
            }));
        }

        [AllowAnonymous]
        [HttpGet("{id:int}")]
        public async Task<IActionResult> ObterCategoria(int id)
        {
            var categoria = await _categoriaService.GetByIdAsync(id);

            if (categoria == null)
            {
                return NotFound();
            }

            return Ok(new
            {
                categoria.Id,
                categoria.Nome,
                categoria.Descricao
            });
        }
    }
}
