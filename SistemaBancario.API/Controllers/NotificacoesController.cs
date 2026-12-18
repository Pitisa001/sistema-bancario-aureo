using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaBancario.API.Data;

namespace SistemaBancario.API.Controllers;

[ApiController, Route("api/notificacoes"), Authorize]
public sealed class NotificacoesController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] int limite = 20, CancellationToken ct = default)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        limite = Math.Clamp(limite, 1, 100);
        var itens = await db.Transacoes.AsNoTracking().Where(t => t.Conta!.UsuarioId == userId)
            .OrderByDescending(t => t.DataHora).Take(limite)
            .Select(t => new { id = t.Id, titulo = t.Tipo.ToString(), mensagem = t.Descricao, valor = t.Valor, data = t.DataHora, contaId = t.ContaId })
            .ToListAsync(ct);
        return Ok(itens);
    }
}
