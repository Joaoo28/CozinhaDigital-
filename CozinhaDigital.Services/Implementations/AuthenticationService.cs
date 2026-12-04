
using CozinhaDigital.Data.Context;
using CozinhaDigital.Models;
using CozinhaDigital.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CozinhaDigital.Services.Implementations
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly CozinhaDigitalContext _context;
        private readonly IPasswordService _passwordService;

        public AuthenticationService(
            CozinhaDigitalContext context,
            IPasswordService passwordService)
        {
            _context = context;
            _passwordService = passwordService;
        }

        public async Task<Utilizador> RegistarAsync(
            string nome, string email, string password)
        {
            var emailNormalizado = email.Trim().ToLowerInvariant();

            bool emailRegistado = await _context.Utilizadores
                .AnyAsync(u => u.Email == emailNormalizado);

            if (emailRegistado)
            {
                throw new InvalidOperationException(
                    "Este email já está registado.");
            }

            var utilizador = new Utilizador
            {
                Nome = nome,
                Email = emailNormalizado
            };

            utilizador.PasswordHash =
                _passwordService.HashPassword(utilizador, password);

            _context.Utilizadores.Add(utilizador);

            await _context.SaveChangesAsync();

            return utilizador;
        }

        public async Task<Utilizador?> LoginAsync(
            string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                return null;
            }

            var emailNormalizado = email.Trim().ToLowerInvariant();

            var utilizador = await _context.Utilizadores
                .SingleOrDefaultAsync(u => u.Email == emailNormalizado);

            if (utilizador == null)
            {
                return null;
            }

            bool passwordValida =
                _passwordService.VerifyPassword(utilizador, password);

            if (!passwordValida)
            {
                return null;
            }

            if (utilizador.Bloqueado)
            {
                throw new InvalidOperationException(
                    "A sua conta está bloqueada. Contacte o administrador.");
            }

            return utilizador;
        }

        public async Task<List<Utilizador>> ListarUtilizadoresAsync()
        {
            return await _context.Utilizadores
                .AsNoTracking()
                .OrderBy(u => u.Nome)
                .ToListAsync();
        }

        public async Task<bool> DefinirBloqueioAsync(
            int id, bool bloqueado)
        {
            var utilizador = await _context.Utilizadores.FindAsync(id);

            if (utilizador == null)
            {
                return false;
            }

            if (bloqueado && utilizador.Tipo == "Administrador")
            {
                throw new InvalidOperationException(
                    "Não é permitido bloquear uma conta de administrador.");
            }

            utilizador.Bloqueado = bloqueado;

            await _context.SaveChangesAsync();

            return true;
        }


        public async Task<Utilizador?> ObterPorIdAsync(int id)
        {
            return await _context.Utilizadores
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == id);
        }


        public async Task<Utilizador?> AtualizarPerfilAsync(
            int id, string nome, string email)
        {
            if (string.IsNullOrWhiteSpace(nome) ||
                string.IsNullOrWhiteSpace(email))
            {
                throw new ArgumentException(
                    "O nome e o email são obrigatórios.");
            }

            var utilizador = await _context.Utilizadores
                .FirstOrDefaultAsync(u => u.Id == id);

            if (utilizador == null)
            {
                return null;
            }

            var emailNormalizado = email.Trim().ToLowerInvariant();

            bool emailExiste = await _context.Utilizadores
                .AnyAsync(u => u.Email == emailNormalizado && u.Id != id);

            if (emailExiste)
            {
                throw new InvalidOperationException(
                    "Este email já está registado.");
            }

            utilizador.Nome = nome.Trim();
            utilizador.Email = emailNormalizado;

            await _context.SaveChangesAsync();

            return utilizador;
        }


        public async Task<bool> AlterarPasswordAsync(
            int id, string passwordAtual, string novaPassword)
        {
            var utilizador = await _context.Utilizadores
                .FirstOrDefaultAsync(u => u.Id == id);

            if (utilizador == null)
            {
                return false;
            }

            bool passwordValida =
                _passwordService.VerifyPassword(
                    utilizador, passwordAtual);

            if (!passwordValida)
            {
                return false;
            }

            utilizador.PasswordHash =
                _passwordService.HashPassword(utilizador, novaPassword);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
