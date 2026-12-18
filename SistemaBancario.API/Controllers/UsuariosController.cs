using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaBancario.API.Data;
using SistemaBancario.API.DTOs;
using SistemaBancario.API.Middlewares;
using SistemaBancario.API.Models;

namespace SistemaBancario.API.Controllers;

[ApiController]
[Route("api/usuarios/me")]
[Authorize]
public sealed class UsuariosController : ControllerBase
{
    private readonly AppDbContext _db;
    public UsuariosController(AppDbContext db) => _db = db;
    private int UsuarioId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<ActionResult<PerfilResponseDto>> ObterPerfil(CancellationToken ct)
    {
        var usuario = await _db.Usuarios.AsNoTracking().SingleOrDefaultAsync(x => x.Id == UsuarioId, ct);
        if (usuario is null || usuario.Status != "Ativo") return Unauthorized();
        return Ok(Mapear(usuario));
    }

    [HttpPut]
    public async Task<ActionResult<PerfilResponseDto>> AtualizarPerfil(AtualizarPerfilDto dto, CancellationToken ct)
    {
        var usuario = await ObterUsuarioAtivo(ct);
        var nome = dto.Nome.Trim();
        if (nome.Length < 3)
            throw new ApiException("O nome deve possuir ao menos 3 caracteres não vazios.", 400);
        usuario.Nome = nome;
        await _db.SaveChangesAsync(ct);
        return Ok(Mapear(usuario));
    }

    [HttpPut("senha")]
    public async Task<IActionResult> AlterarSenha(AlterarSenhaDto dto, CancellationToken ct)
    {
        if (Encoding.UTF8.GetByteCount(dto.NovaSenha) > 72)
            throw new ApiException("A nova senha excede o limite aceito pelo BCrypt.", 400);
        var usuario = await ObterUsuarioAtivo(ct);
        if (!BCrypt.Net.BCrypt.Verify(dto.SenhaAtual, usuario.SenhaHash))
            throw new ApiException("Senha atual incorreta.", 400);
        if (dto.SenhaAtual == dto.NovaSenha)
            throw new ApiException("A nova senha deve ser diferente da senha atual.", 400);
        usuario.SenhaHash = BCrypt.Net.BCrypt.HashPassword(dto.NovaSenha);
        usuario.TokenVersion++;
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    [HttpDelete]
    public async Task<IActionResult> EncerrarCadastro(EncerrarCadastroDto dto, CancellationToken ct)
    {
        var usuario = await _db.Usuarios.Include(x => x.Contas)
            .SingleOrDefaultAsync(x => x.Id == UsuarioId, ct);
        if (usuario is null || usuario.Status != "Ativo") throw new ApiException("Cadastro não encontrado ou já encerrado.", 404);
        if (!BCrypt.Net.BCrypt.Verify(dto.Senha, usuario.SenhaHash))
            throw new ApiException("Senha incorreta. O cadastro não foi encerrado.", 400);
        if (usuario.Contas.Any(c => c.Ativa || c.Saldo != 0m))
            throw new ApiException("Antes de encerrar o cadastro, encerre todas as contas e deixe os saldos zerados. O histórico financeiro será preservado.", 409);

        // Preserva UsuarioId, contas e transações. Remove os identificadores pessoais do registro operacional
        // e libera o e-mail original para um novo cadastro, sem apagar o histórico financeiro.
        usuario.Nome = "Usuário encerrado";
        usuario.Email = $"encerrado-{usuario.Id}-{Guid.NewGuid():N}@encerrado.invalid";
        usuario.SenhaHash = BCrypt.Net.BCrypt.HashPassword(Convert.ToBase64String(RandomNumberGenerator.GetBytes(32)));
        usuario.Status = "Encerrado";
        usuario.DataEncerramento = DateTime.UtcNow;
        usuario.TokenVersion++;
        await _db.SaveChangesAsync(ct);
        return Ok(new { mensagem = "Cadastro encerrado. O histórico financeiro foi preservado e o e-mail está disponível para novo cadastro." });
    }

    private async Task<Usuario> ObterUsuarioAtivo(CancellationToken ct)
    {
        var usuario = await _db.Usuarios.SingleOrDefaultAsync(x => x.Id == UsuarioId, ct);
        if (usuario is null || usuario.Status != "Ativo") throw new ApiException("Usuário não encontrado ou inativo.", 401);
        return usuario;
    }

    private static PerfilResponseDto Mapear(Usuario u) => new()
    { Id = u.Id, Nome = u.Nome, Email = u.Email, Role = u.Role, DataCadastro = u.DataCadastro };
}
