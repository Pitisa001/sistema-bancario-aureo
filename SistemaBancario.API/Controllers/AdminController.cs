using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaBancario.API.Data;

namespace SistemaBancario.API.Controllers;

[ApiController, Route("api/admin"), Authorize(Roles = "Admin")]
public sealed class AdminController(AppDbContext db) : ControllerBase
{
    [HttpGet("resumo")]
    public async Task<IActionResult> Resumo(CancellationToken ct)
    {
        var usuarios = db.Usuarios.AsNoTracking(); var contas = db.Contas.AsNoTracking(); var transacoes = db.Transacoes.AsNoTracking();
        return Ok(new {
            totalUsuarios = await usuarios.CountAsync(u => u.Status == "Ativo", ct),
            usuariosEncerrados = await usuarios.CountAsync(u => u.Status != "Ativo", ct),
            totalContas = await contas.CountAsync(ct),
            contasAtivas = await contas.CountAsync(c => c.Ativa, ct),
            saldoAgregado = await contas.Where(c => c.Ativa).SumAsync(c => (decimal?)c.Saldo, ct) ?? 0m,
            transacoesHoje = await transacoes.CountAsync(t => t.DataHora >= DateTime.UtcNow.Date, ct)
        });
    }

    [HttpGet("usuarios")]
    public async Task<IActionResult> Usuarios([FromQuery] string? busca, [FromQuery] int pagina = 1, [FromQuery] int tamanho = 20, CancellationToken ct = default)
    {
        pagina = Math.Clamp(pagina, 1, 100000); tamanho = Math.Clamp(tamanho, 1, 100);
        var query = db.Usuarios.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(busca)) query = query.Where(u => u.Nome.Contains(busca) || u.Email.Contains(busca));
        var total = await query.CountAsync(ct);
        var itens = await query.OrderBy(u => u.Nome).Skip((pagina - 1) * tamanho).Take(tamanho)
            .Select(u => new { u.Id, u.Nome, u.Email, u.Role, u.Status, u.DataCadastro }).ToListAsync(ct);
        return Ok(new { pagina, tamanho, total, itens });
    }
}
