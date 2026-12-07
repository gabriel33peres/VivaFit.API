using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using VivaFit.API.Data;
using VivaFit.API.DTOs;
using VivaFit.API.Models;

namespace VivaFit.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private const int IteracoesHash = 120_000;
    private readonly VivaFitDbContext _context;
    private readonly IConfiguration _configuration;

    public AuthController(
        VivaFitDbContext context,
        IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    [HttpPost("registrar")]
    public async Task<IActionResult> Registrar([FromBody] RegistroDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();

        var emailExiste = await _context.Usuarios
            .AnyAsync(usuario => usuario.Email == email);

        if (emailExiste)
        {
            return Conflict(new { mensagem = "E-mail já cadastrado." });
        }

        var salt = RandomNumberGenerator.GetBytes(16);
        var hash = Rfc2898DeriveBytes.Pbkdf2(
            dto.Senha,
            salt,
            IteracoesHash,
            HashAlgorithmName.SHA256,
            32);

        var usuario = new Usuario
        {
            Nome = dto.Nome.Trim(),
            Email = email,
            SenhaHash = $"{Convert.ToBase64String(salt)}:{Convert.ToBase64String(hash)}",
            DataCadastro = DateTime.UtcNow,
            Ativo = true
        };

        _context.Usuarios.Add(usuario);
        await _context.SaveChangesAsync();

        return Created(
            "/api/Auth/login",
            new
            {
                usuario.Id,
                usuario.Nome,
                usuario.Email
            });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        var usuario = await _context.Usuarios
            .SingleOrDefaultAsync(item => item.Email == email && item.Ativo);

        if (usuario is null || !VerificarSenha(dto.Senha, usuario.SenhaHash))
        {
            return Unauthorized(new { mensagem = "Credenciais inválidas." });
        }

        var jwtKey = _configuration["Jwt:Key"];

        if (string.IsNullOrWhiteSpace(jwtKey) || Encoding.UTF8.GetByteCount(jwtKey) < 32)
        {
            throw new InvalidOperationException(
                "A chave JWT deve possuir pelo menos 32 bytes. Configure Jwt:Key.");
        }

        var issuer = _configuration["Jwt:Issuer"];
        var audience = _configuration["Jwt:Audience"];
        var chave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        var credenciais = new SigningCredentials(chave, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new Claim(ClaimTypes.Name, usuario.Nome),
            new Claim(ClaimTypes.Email, usuario.Email)
        };

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddHours(4),
            signingCredentials: credenciais);

        return Ok(new
        {
            token = new JwtSecurityTokenHandler().WriteToken(token),
            tipo = "Bearer",
            expiraEm = token.ValidTo
        });
    }

    private static bool VerificarSenha(string senha, string senhaArmazenada)
    {
        try
        {
            var partes = senhaArmazenada.Split(':');

            if (partes.Length != 2)
            {
                return false;
            }

            var salt = Convert.FromBase64String(partes[0]);
            var hashEsperado = Convert.FromBase64String(partes[1]);
            var hashInformado = Rfc2898DeriveBytes.Pbkdf2(
                senha,
                salt,
                IteracoesHash,
                HashAlgorithmName.SHA256,
                32);

            return CryptographicOperations.FixedTimeEquals(
                hashEsperado,
                hashInformado);
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
