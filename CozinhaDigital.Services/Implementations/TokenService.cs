
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using CozinhaDigital.Models;
using CozinhaDigital.Services.Dtos;
using CozinhaDigital.Services.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace CozinhaDigital.Services.Implementations
{
    public class TokenService : ITokenService
    {
        private readonly IConfiguration _configuration;

        public TokenService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public TokenDto GenerateToken(Utilizador utilizador)
        {
            var keySettings = _configuration["JwtSettings:Key"];
            var issuer = _configuration["JwtSettings:Issuer"];
            var audience = _configuration["JwtSettings:Audience"];

            var expirationText =
                _configuration["JwtSettings:ExpirationInMinutes"];

            if (string.IsNullOrWhiteSpace(keySettings) ||
                string.IsNullOrWhiteSpace(issuer) ||
                string.IsNullOrWhiteSpace(audience) ||
                !int.TryParse(expirationText, out var expirationMinutes) ||
                expirationMinutes <= 0)
            {
                throw new InvalidOperationException(
                    "A configuração JwtSettings está incompleta.");
            }

            var keyBytes = Convert.FromBase64String(keySettings);

            if (keyBytes.Length < 32)
            {
                throw new InvalidOperationException(
                    "A chave JWT deve ter pelo menos 32 bytes.");
            }

            var key = new SymmetricSecurityKey(keyBytes);

            var credentials = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256);

            var expires = DateTime.UtcNow.AddMinutes(expirationMinutes);

            var claims = new List<Claim>
            {
                new Claim("sub", utilizador.Id.ToString()),
                new Claim("name", utilizador.Nome),
                new Claim("email", utilizador.Email),
                new Claim("role", utilizador.Tipo)
            };

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: expires,
                signingCredentials: credentials
            );

            return new TokenDto
            {
                AccessToken =
                    new JwtSecurityTokenHandler().WriteToken(token),

                ExpiresAtUtc = expires
            };
        }
    }
}
