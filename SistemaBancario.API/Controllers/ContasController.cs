using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaBancario.API.DTOs;
using SistemaBancario.API.Services;

namespace SistemaBancario.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ContasController : ControllerBase
{
    private readonly IContaService _contaService;

    public ContasController(IContaService contaService)
    {
        _contaService = contaService;
    }

    private int ObterUsuarioId() =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private string ObterRole() =>
        User.FindFirstValue(ClaimTypes.Role) ?? "Cliente";

    [HttpGet]
    public async Task<IActionResult> Listar()
    {
        var contas = await _contaService.ListarAsync(ObterUsuarioId(), ObterRole());
        return Ok(contas);
    }

    [HttpGet("admin/todas")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> ListarTodasAdmin()
    {
        var contas = await _contaService.ListarAsync(ObterUsuarioId(), "Admin");
        return Ok(contas);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObterPorId(int id)
    {
        var conta = await _contaService.ObterPorIdAsync(id, ObterUsuarioId(), ObterRole());
        return Ok(conta);
    }

    [HttpPost]
    public async Task<IActionResult> Criar([FromBody] CriarContaDto dto)
    {
        var conta = await _contaService.CriarAsync(dto, ObterUsuarioId());
        return CreatedAtAction(nameof(ObterPorId), new { id = conta.Id }, conta);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Atualizar(int id, [FromBody] AtualizarContaDto dto)
    {
        var conta = await _contaService.AtualizarAsync(id, dto, ObterUsuarioId(), ObterRole());
        return Ok(conta);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Remover(int id)
    {
        await _contaService.RemoverAsync(id, ObterUsuarioId(), ObterRole());
        return NoContent();
    }
}
