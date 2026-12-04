
using CozinhaDigital.API.DTOs;
using CozinhaDigital.Models;
using CozinhaDigital.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace CozinhaDigital.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class IngredientesController : ControllerBase
    {
        private readonly IIngredienteService _ingredienteService;

        public IngredientesController(
            IIngredienteService ingredienteService)
        {
            _ingredienteService = ingredienteService;
        }


        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> ListarIngredientes()
        {
            var ingredientes = await _ingredienteService.GetAllAsync();

            return Ok(ingredientes.Select(i => new
            {
                i.Id,
                i.Nome,
                i.UnidadeMedida
            }));
        }


        [AllowAnonymous]                                        
        [HttpGet("{id:int}")]
        public async Task<IActionResult> ObterIngrediente(int id)
        {
            var ingrediente =
                await _ingredienteService.GetByIdAsync(id);

            if (ingrediente == null)
            {
                return NotFound();
            }

            return Ok(new
            {
                ingrediente.Id,
                ingrediente.Nome,
                ingrediente.UnidadeMedida
            });
        }


        [HttpPost]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> CriarIngrediente(
            [FromBody] IngredienteDto dados)
        {
            var ingrediente = new Ingrediente
            {
                Nome = dados.Nome.Trim(),
                UnidadeMedida = dados.UnidadeMedida.Trim()
            };

            var criado =
                await _ingredienteService.CreateAsync(ingrediente);

            return CreatedAtAction(
                nameof(ObterIngrediente),
                new { id = criado.Id },
                new
                {
                    criado.Id,
                    criado.Nome,
                    criado.UnidadeMedida
                });
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> EditarIngrediente(
            int id,
            [FromBody] IngredienteDto dados)
        {
            var ingrediente = new Ingrediente
            {
                Id = id,
                Nome = dados.Nome.Trim(),
                UnidadeMedida = dados.UnidadeMedida.Trim()
            };

            var atualizado =
                await _ingredienteService.UpdateAsync(ingrediente);

            if (!atualizado)
            {
                return NotFound();
            }

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> EliminarIngrediente(int id)
        {
            try
            {
                var eliminado =
                    await _ingredienteService.DeleteAsync(id);

                if (!eliminado)
                {
                    return NotFound();
                }

                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { mensagem = ex.Message });
            }
        }
    }
}
