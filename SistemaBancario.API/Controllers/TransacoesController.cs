using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaBancario.API.DTOs;
using SistemaBancario.API.Services;

namespace SistemaBancario.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TransacoesController : ControllerBase
{
    private readonly ITransacaoService _transacaoService;

    public TransacoesController(ITransacaoService transacaoService)
    {
        _transacaoService = transacaoService;
    }

    private int ObterUsuarioId() =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private string ObterRole() =>
        User.FindFirstValue(ClaimTypes.Role) ?? "Cliente";

    [HttpPost("{contaId:int}/depositar")]
    public async Task<IActionResult> Depositar(int contaId, [FromBody] OperacaoBancariaDto dto)
    {
        var resultado = await _transacaoService.DepositarAsync(contaId, dto, ObterUsuarioId(), ObterRole());
        return Ok(resultado);
    }

    [HttpPost("{contaId:int}/sacar")]
    public async Task<IActionResult> Sacar(int contaId, [FromBody] OperacaoBancariaDto dto)
    {
        var resultado = await _transacaoService.SacarAsync(contaId, dto, ObterUsuarioId(), ObterRole());
        return Ok(resultado);
    }

    [HttpGet("{contaId:int}/extrato")]
    public async Task<IActionResult> Extrato(int contaId)
    {
        var extrato = await _transacaoService.ListarExtratoAsync(contaId, ObterUsuarioId(), ObterRole());
        return Ok(extrato);
    }
}
