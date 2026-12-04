
using CozinhaDigital.Data.Context;
using CozinhaDigital.Data.Repositories;
using CozinhaDigital.Services.Interfaces;
using CozinhaDigital.Services.Implementations;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Extensions.DependencyInjection;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler =
            ReferenceHandler.IgnoreCycles;
    });

builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularLocal", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();
builder.Services.AddScoped<IPasswordService, PasswordService>();
builder.Services.AddScoped<ITokenService, TokenService>();

builder.Services.AddScoped<ReceitaRepository>();
builder.Services.AddScoped<IReceitaService, ReceitaService>();

builder.Services.AddScoped<ComentarioRepository>();
builder.Services.AddScoped<IComentarioService, ComentarioService>();

builder.Services.AddScoped<AvaliacaoRepository>();
builder.Services.AddScoped<IAvaliacaoService, AvaliacaoService>();

builder.Services.AddScoped<FavoritoRepository>();
builder.Services.AddScoped<IFavoritoService, FavoritoService>();

builder.Services.AddScoped<IngredienteRepository>();
builder.Services.AddScoped<IIngredienteService, IngredienteService>();

builder.Services.AddScoped<CategoriaRepository>();
builder.Services.AddScoped<ICategoriaService, CategoriaService>();

builder.Services.AddDbContext<CozinhaDigitalContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

var keyText = builder.Configuration["JwtSettings:Key"]
    ?? throw new ArgumentException("Missing configuration key");

var keyBytes = Convert.FromBase64String(keyText);

if (keyBytes.Length < 32)
{
    throw new InvalidOperationException(
        "The JWT key needs at least 32 bytes.");
}

var issuer = builder.Configuration["JwtSettings:Issuer"];
var audience = builder.Configuration["JwtSettings:Audience"];
var expiration = builder.Configuration.GetValue<int>(
    "JwtSettings:ExpirationInMinutes");

if (string.IsNullOrWhiteSpace(issuer) ||
    string.IsNullOrWhiteSpace(audience) ||
    expiration <= 0)
{
    throw new InvalidOperationException(
        "Complete the JwtSettings configuration.");
}

builder.Services.AddAuthentication(
    JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;

        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(keyBytes),
                ValidAlgorithms = new[] { SecurityAlgorithms.HmacSha256 },

                ValidateIssuer = true,
                ValidIssuer = issuer,

                ValidateAudience = true,
                ValidAudience = audience,

                ValidateLifetime = true,
                RequireExpirationTime = true,
                ClockSkew = TimeSpan.Zero,

                NameClaimType = "name",
                RoleClaimType = "role"
            };

        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = async context =>
            {
                var subject = context.Principal?
                    .FindFirst("sub")?.Value;

                if (!int.TryParse(subject, out var id) || id <= 0)
                {
                    context.Fail("A valid user ID is required.");
                    return;
                }

                var db = context.HttpContext.RequestServices
                    .GetRequiredService<CozinhaDigitalContext>();

                var utilizador = await db.Utilizadores
                    .AsNoTracking()
                    .Where(u => u.Id == id)
                    .Select(u => new { u.Bloqueado })
                    .SingleOrDefaultAsync(
                        context.HttpContext.RequestAborted);

                if (utilizador == null || utilizador.Bloqueado)
                {
                    context.Fail("This account is blocked or does not exist.");
                }
            }
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddOpenApi();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider
        .GetRequiredService<CozinhaDigitalContext>();

    await context.Database.MigrateAsync();
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseCors("AngularLocal");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
