using System.Data;
using Microsoft.EntityFrameworkCore;
using SistemaBancario.API.Data;
using SistemaBancario.API.DTOs;
using SistemaBancario.API.Enums;
using SistemaBancario.API.Middlewares;
using SistemaBancario.API.Models;
using SistemaBancario.API.Repositories;

namespace SistemaBancario.API.Services;

public class TransacaoService : ITransacaoService
{
    private readonly IContaRepository _contaRepository;
    private readonly ITransacaoRepository _transacaoRepository;
    private readonly AppDbContext _context;

    public TransacaoService(IContaRepository contaRepository, ITransacaoRepository transacaoRepository, AppDbContext context)
    {
        _contaRepository = contaRepository;
        _transacaoRepository = transacaoRepository;
        _context = context;
    }

    public async Task<OperacaoResultadoDto> DepositarAsync(int contaId, OperacaoBancariaDto dto, int usuarioId, string role)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        var conta = await ValidarContaAsync(contaId, usuarioId, role);

        conta.Saldo += dto.Valor;

        var transacao = new Transacao
        {
            ContaId = conta.Id,
            Tipo = TipoTransacao.Deposito,
            Valor = dto.Valor,
            TaxaAplicada = 0m,
            Descricao = string.IsNullOrWhiteSpace(dto.Descricao) ? "Depósito em conta" : dto.Descricao.Trim()
        };

        await _contaRepository.AtualizarAsync(conta);
        await _transacaoRepository.AdicionarAsync(transacao);
        await transaction.CommitAsync();

        return new OperacaoResultadoDto
        {
            Mensagem = "Depósito realizado com sucesso.",
            SaldoAtual = conta.Saldo,
            Transacao = MapearParaDto(transacao)
        };
    }

    public async Task<OperacaoResultadoDto> SacarAsync(int contaId, OperacaoBancariaDto dto, int usuarioId, string role)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        var conta = await ValidarContaAsync(contaId, usuarioId, role);

        var taxa = CalcularTaxaSaque(conta.Tipo, dto.Valor);
        var valorTotalDebito = dto.Valor + taxa;

        if (conta.Saldo < valorTotalDebito)
            throw new ApiException(
                $"Saldo insuficiente. Saque de R$ {dto.Valor:F2} + taxa de R$ {taxa:F2} exige R$ {valorTotalDebito:F2}, mas seu saldo é R$ {conta.Saldo:F2}.",
                400);

        conta.Saldo -= valorTotalDebito;

        var transacao = new Transacao
        {
            ContaId = conta.Id,
            Tipo = TipoTransacao.Saque,
            Valor = dto.Valor,
            TaxaAplicada = taxa,
            Descricao = string.IsNullOrWhiteSpace(dto.Descricao) ? $"Saque ({conta.Tipo})" : dto.Descricao.Trim()
        };

        await _contaRepository.AtualizarAsync(conta);
        await _transacaoRepository.AdicionarAsync(transacao);
        await transaction.CommitAsync();

        return new OperacaoResultadoDto
        {
            Mensagem = taxa > 0
                ? $"Saque realizado com sucesso. Taxa aplicada: R$ {taxa:F2}."
                : "Saque realizado com sucesso (isento de taxa).",
            SaldoAtual = conta.Saldo,
            Transacao = MapearParaDto(transacao)
        };
    }

    public async Task<IEnumerable<TransacaoResponseDto>> ListarExtratoAsync(int contaId, int usuarioId, string role)
    {
        await ValidarContaAsync(contaId, usuarioId, role, exigirAtiva: false);
        var transacoes = await _transacaoRepository.ListarPorContaAsync(contaId);
        return transacoes.Select(MapearParaDto);
    }

    private async Task<Conta> ValidarContaAsync(int contaId, int usuarioId, string role, bool exigirAtiva = true)
    {
        var conta = await _contaRepository.ObterPorIdAsync(contaId);
        if (conta is null)
            throw new ApiException("Conta não encontrada.", 404);

        if (conta.UsuarioId != usuarioId && role != "Admin")
            throw new ApiException("Acesso negado. Você só pode movimentar sua própria conta.", 403);

        if (exigirAtiva && !conta.Ativa)
            throw new ApiException("Esta conta está inativa e não permite movimentações.", 400);

        return conta;
    }

    private static decimal CalcularTaxaSaque(TipoConta tipo, decimal valor) => tipo switch
    {
        TipoConta.Corrente => 2.50m,
        TipoConta.Empresarial => Math.Round(valor * 0.015m, 2),
        TipoConta.Poupanca => 0m,
        _ => 0m
    };

    private static TransacaoResponseDto MapearParaDto(Transacao t) => new()
    {
        Id = t.Id,
        Tipo = t.Tipo.ToString(),
        Valor = t.Valor,
        TaxaAplicada = t.TaxaAplicada,
        Descricao = t.Descricao,
        DataHora = t.DataHora,
        ContaId = t.ContaId
    };
}
