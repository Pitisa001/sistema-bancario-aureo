using System.Data;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaBancario.API.Data;
using SistemaBancario.API.DTOs;
using SistemaBancario.API.Enums;
using SistemaBancario.API.Middlewares;
using SistemaBancario.API.Models;

namespace SistemaBancario.API.Controllers;

[ApiController, Route("api/[controller]"), Authorize]
public sealed class TransferenciasController(AppDbContext db) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Criar([FromBody] TransferenciaDto dto, CancellationToken ct)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        if (dto.ContaOrigemId == dto.ContaDestinoId)
            throw new ApiException("A conta de origem e destino devem ser diferentes.", 400);
        await using var tx = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
        var ids = new[] { dto.ContaOrigemId, dto.ContaDestinoId }.Order().ToArray();
        var contas = await db.Contas.Where(c => ids.Contains(c.Id)).OrderBy(c => c.Id).ToListAsync(ct);
        var origem = contas.SingleOrDefault(c => c.Id == dto.ContaOrigemId);
        var destino = contas.SingleOrDefault(c => c.Id == dto.ContaDestinoId);
        if (origem is null || destino is null) throw new ApiException("Conta não encontrada.", 404);
        if (origem.UsuarioId != userId) throw new ApiException("Você só pode transferir valores da sua própria conta.", 403);
        if (!origem.Ativa || !destino.Ativa) throw new ApiException("As duas contas precisam estar ativas.", 409);
        if (origem.Saldo < dto.Valor) throw new ApiException("Saldo insuficiente para realizar a transferência.", 409);
        var referencia = Guid.NewGuid().ToString("N");
        var descricao = string.IsNullOrWhiteSpace(dto.Descricao) ? "Transferência entre contas" : dto.Descricao.Trim();
        origem.Saldo -= dto.Valor;
        destino.Saldo += dto.Valor;
        db.Transacoes.AddRange(
            new Transacao { ContaId = origem.Id, Tipo = TipoTransacao.TransferenciaEnviada, Valor = dto.Valor, Descricao = $"{descricao} · Ref. {referencia} · Destino {destino.NumeroConta}" },
            new Transacao { ContaId = destino.Id, Tipo = TipoTransacao.TransferenciaRecebida, Valor = dto.Valor, Descricao = $"{descricao} · Ref. {referencia} · Origem {origem.NumeroConta}" });
        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
        return Ok(new { mensagem = "Transferência realizada com sucesso.", referencia, valor = dto.Valor, saldoOrigem = origem.Saldo, saldoDestino = destino.Saldo });
    }
}
