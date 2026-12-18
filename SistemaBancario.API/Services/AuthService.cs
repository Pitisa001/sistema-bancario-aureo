using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SistemaBancario.API.DTOs;
using SistemaBancario.API.Middlewares;
using SistemaBancario.API.Models;
using SistemaBancario.API.Repositories;

namespace SistemaBancario.API.Services;

public class AuthService : IAuthService
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IConfiguration _configuration;

    public AuthService(IUsuarioRepository usuarioRepository, IConfiguration configuration)
    {
        _usuarioRepository = usuarioRepository;
        _configuration = configuration;
    }

    public async Task<AuthResponseDto> RegistrarAsync(RegistroDto dto)
    {
        var nome = dto.Nome.Trim();
        if (nome.Length < 3)
            throw new ApiException("O nome deve possuir ao menos 3 caracteres não vazios.", 400);

        var emailNormalizado = dto.Email.Trim().ToLowerInvariant();
        var existente = await _usuarioRepository.ObterPorEmailAsync(emailNormalizado);
        if (existente is not null && existente.Status == "Ativo")
            throw new ApiException("Não foi possível concluir o cadastro com os dados informados.", 409);

        var usuario = new Usuario
        {
            Nome = nome,
            Email = emailNormalizado,
            SenhaHash = BCrypt.Net.BCrypt.HashPassword(dto.Senha),
            Role = "Cliente"
        };

        try
        {
            await _usuarioRepository.AdicionarAsync(usuario);
        }
        catch (DbUpdateException)
        {
            if (await _usuarioRepository.ObterPorEmailAsync(emailNormalizado) is not null)
                throw new ApiException("Não foi possível concluir o cadastro com os dados informados.", 409);
            throw;
        }

        return GerarToken(usuario);
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
    {
        var emailNormalizado = dto.Email.Trim().ToLowerInvariant();
        var usuario = await _usuarioRepository.ObterPorEmailAsync(emailNormalizado);

        if (usuario is null || usuario.Status != "Ativo" || !BCrypt.Net.BCrypt.Verify(dto.Senha, usuario.SenhaHash))
            throw new ApiException("E-mail ou senha inválidos.", 401);

        return GerarToken(usuario);
    }

    private AuthResponseDto GerarToken(Usuario usuario)
    {
        var jwtKey = _configuration["Jwt:Key"]
            ?? throw new InvalidOperationException("A configuração Jwt:Key não foi definida.");
        var issuer = _configuration["Jwt:Issuer"]
            ?? throw new InvalidOperationException("A configuração Jwt:Issuer não foi definida.");
        var audience = _configuration["Jwt:Audience"]
            ?? throw new InvalidOperationException("A configuração Jwt:Audience não foi definida.");
        var expireHours = _configuration.GetValue<int?>("Jwt:ExpireHours") ?? 2;
        if (expireHours is < 1 or > 24)
            throw new InvalidOperationException("Jwt:ExpireHours deve estar entre 1 e 24.");

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new Claim(ClaimTypes.Name, usuario.Nome),
            new Claim(ClaimTypes.Email, usuario.Email),
            new Claim(ClaimTypes.Role, usuario.Role),
            new Claim("token_version", usuario.TokenVersion.ToString())
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expiracao = DateTime.UtcNow.AddHours(expireHours);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: expiracao,
            signingCredentials: creds
        );

        return new AuthResponseDto
        {
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            Expiracao = expiracao,
            UsuarioId = usuario.Id,
            Nome = usuario.Nome,
            Email = usuario.Email,
            Role = usuario.Role
        };
    }
}
