
    using CozinhaDigital.API.DTOs;
    using CozinhaDigital.Services.Interfaces;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Authorization;

    namespace CozinhaDigital.API.Controllers
    {
        [ApiController]
        [Route("api/[controller]")]
        public class UtilizadoresController : ControllerBase
        {
            private readonly IAuthenticationService _authenticationService;
            private readonly ITokenService _tokenService;

            public UtilizadoresController(
                IAuthenticationService authenticationService,
                ITokenService tokenService)
            {
                _authenticationService = authenticationService;
                _tokenService = tokenService;
            }

            [HttpPost("registar")]
            public async Task<IActionResult> Registar(
                RegistarUtilizadorDto dados)
            {
                try
                {
                    var utilizador = await _authenticationService.RegistarAsync(
                        dados.Nome,
                        dados.Email,
                        dados.Password);

                    return Ok(new
                    {
                        utilizador.Id,
                        utilizador.Nome,
                        utilizador.Email
                    });
                }
                catch (InvalidOperationException ex)
                {
                    return Conflict(new { mensagem = ex.Message });
                }
            }

            [HttpPost("login")]
            public async Task<IActionResult> Login(
         LoginUtilizadorDto dados)
            {
                try
                {
                    var utilizador = await _authenticationService.LoginAsync(
                        dados.Email,
                        dados.Password);

                    if (utilizador == null)
                    {
                        return Unauthorized(new
                        {
                            mensagem = "Email ou palavra-passe inválidos."
                        });
                    }

                    var tokenDto = _tokenService.GenerateToken(utilizador);

                    return Ok(new
                    {
                        tokenDto.AccessToken,
                        tokenDto.ExpiresAtUtc,
                        Utilizador = new
                        {
                            utilizador.Id,
                            utilizador.Nome,
                            utilizador.Email,
                            utilizador.Tipo
                        }
                    });
                }
                catch (InvalidOperationException ex)
                {
                    return StatusCode(403, new
                    {
                        mensagem = ex.Message
                    });
                }
            }

            [HttpGet]
            [Authorize(Roles = "Administrador")]
            public async Task<IActionResult> ListarUtilizadores()
            {
                var utilizadores =
                    await _authenticationService.ListarUtilizadoresAsync();

                return Ok(utilizadores.Select(u => new
                {
                    u.Id,
                    u.Nome,
                    u.Email,
                    u.Tipo,
                    u.Bloqueado
                }));
            }

            [HttpPut("{id}/bloquear")]
            [Authorize(Roles = "Administrador")]
            public async Task<IActionResult> BloquearUtilizador(int id)
            {
                try
                {
                    var resultado =
                        await _authenticationService.DefinirBloqueioAsync(
                            id, true);

                    if (!resultado)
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

            [HttpPut("{id}/desbloquear")]
            [Authorize(Roles = "Administrador")]
            public async Task<IActionResult> DesbloquearUtilizador(int id)
            {
                var resultado =
                    await _authenticationService.DefinirBloqueioAsync(
                        id, false);

                if (!resultado)
                {
                    return NotFound();
                }

                return NoContent();
            }

            [HttpGet("perfil")]
            [Authorize]
            public async Task<IActionResult> ObterPerfil()
            {
                if (!int.TryParse(
                    User.FindFirst("sub")?.Value, out var utilizadorId))
                {
                    return Unauthorized();
                }

                var utilizador =
                    await _authenticationService.ObterPorIdAsync(utilizadorId);

                if (utilizador == null)
                {
                    return NotFound();
                }

                return Ok(new
                {
                    utilizador.Id,
                    utilizador.Nome,
                    utilizador.Email,
                    utilizador.Tipo
                });
            }

            [HttpPut("perfil")]
            [Authorize]
            public async Task<IActionResult> AtualizarPerfil(
                [FromBody] AtualizarPerfilDto dados)
            {
                if (!int.TryParse(
                    User.FindFirst("sub")?.Value, out var utilizadorId))
                {
                    return Unauthorized();
                }

                try
                {
                    var utilizador =
                        await _authenticationService.AtualizarPerfilAsync(
                            utilizadorId,
                            dados.Nome,
                            dados.Email);

                    if (utilizador == null)
                    {
                        return NotFound();
                    }

                    return Ok(new
                    {
                        utilizador.Id,
                        utilizador.Nome,
                        utilizador.Email
                    });
                }
                catch (InvalidOperationException ex)
                {
                    return Conflict(new { mensagem = ex.Message });
                }
                catch (ArgumentException ex)
                {
                    return BadRequest(new { mensagem = ex.Message });
                }
            }

            [HttpPut("perfil/password")]
            [Authorize]
            public async Task<IActionResult> AlterarPassword(
                [FromBody] AlterarPasswordDto dados)
            {
                if (!int.TryParse(
                    User.FindFirst("sub")?.Value, out var utilizadorId))
                {
                    return Unauthorized();
                }

                var alterada =
                    await _authenticationService.AlterarPasswordAsync(
                        utilizadorId,
                        dados.PasswordAtual,
                        dados.NovaPassword);

                if (!alterada)
                {
                    return BadRequest(new
                    {
                        mensagem = "A password atual está incorreta."
                    });
                }

                return Ok(new
                {
                    mensagem = "Password alterada com sucesso."
                });
            }

        }
    }
