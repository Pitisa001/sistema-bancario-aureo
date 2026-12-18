using System.Security.Cryptography;
using SistemaBancario.API.DTOs;
using SistemaBancario.API.Middlewares;
using SistemaBancario.API.Models;
using SistemaBancario.API.Repositories;

namespace SistemaBancario.API.Services;

public class ContaService : IContaService
{
    private readonly IContaRepository _contaRepository;

    public ContaService(IContaRepository contaRepository)
    {
        _contaRepository = contaRepository;
    }

    public async Task<IEnumerable<ContaResponseDto>> ListarAsync(int usuarioId, string role)
    {
        var contas = role == "Admin"
            ? await _contaRepository.ListarTodasAsync()
            : await _contaRepository.ListarPorUsuarioAsync(usuarioId);

        return contas.Select(MapearParaDto);
    }

    public async Task<ContaResponseDto> ObterPorIdAsync(int id, int usuarioId, string role)
    {
        var conta = await BuscarEValidarAcessoAsync(id, usuarioId, role);
        return MapearParaDto(conta);
    }

    public async Task<ContaResponseDto> CriarAsync(CriarContaDto dto, int usuarioId)
    {
        // Saldo inicial informado pelo cliente permitiria criar dinheiro sem lastro e sem lançamento.
        if (dto.SaldoInicial != 0m)
            throw new ApiException("Contas novas devem ser abertas com saldo zero. Realize um depósito após a abertura.", 400);

        for (var tentativa = 0; tentativa < 5; tentativa++)
        {
            var numeroConta = $"{RandomNumberGenerator.GetInt32(10000, 100000)}-{RandomNumberGenerator.GetInt32(0, 10)}";
            if (await _contaRepository.ExisteNumeroContaAsync(numeroConta))
                continue;

            var conta = new Conta
            {
                NumeroConta = numeroConta,
                Tipo = dto.Tipo,
                Saldo = 0m,
                Ativa = true,
                UsuarioId = usuarioId
            };

            await _contaRepository.AdicionarAsync(conta);
            return MapearParaDto(conta);
        }

        throw new ApiException("Não foi possível gerar um número de conta exclusivo. Tente novamente.", 503);
    }

    public async Task<ContaResponseDto> AtualizarAsync(int id, AtualizarContaDto dto, int usuarioId, string role)
    {
        var conta = await BuscarEValidarAcessoAsync(id, usuarioId, role);

        if (!conta.Ativa && dto.Ativa)
            throw new ApiException("Uma conta encerrada não pode ser reativada. Abra uma nova conta.", 409);

        if (conta.Ativa && !dto.Ativa && conta.Saldo != 0m)
            throw new ApiException("Não é possível encerrar uma conta com saldo diferente de zero.", 409);

        if (conta.Tipo != dto.Tipo && await _contaRepository.TemTransacoesAsync(conta.Id))
            throw new ApiException("O tipo de uma conta com movimentações não pode ser alterado.", 409);

        conta.Tipo = dto.Tipo;
        conta.Ativa = dto.Ativa;

        await _contaRepository.AtualizarAsync(conta);
        return MapearParaDto(conta);
    }

    public async Task RemoverAsync(int id, int usuarioId, string role)
    {
        var conta = await BuscarEValidarAcessoAsync(id, usuarioId, role);

        if (conta.Saldo != 0m)
            throw new ApiException("Não é possível encerrar uma conta com saldo diferente de zero. Zere o saldo antes.", 409);

        // Encerramento lógico: preserva o histórico financeiro e evita exclusão em cascata.
        conta.Ativa = false;
        await _contaRepository.AtualizarAsync(conta);
    }

    private async Task<Conta> BuscarEValidarAcessoAsync(int contaId, int usuarioId, string role)
    {
        var conta = await _contaRepository.ObterPorIdAsync(contaId);
        if (conta is null)
            throw new ApiException("Conta não encontrada.", 404);

        if (conta.UsuarioId != usuarioId && role != "Admin")
            throw new ApiException("Acesso negado. Você só pode acessar os dados da sua própria conta.", 403);

        return conta;
    }

    private static ContaResponseDto MapearParaDto(Conta c) => new()
    {
        Id = c.Id,
        NumeroConta = c.NumeroConta,
        Tipo = c.Tipo.ToString(),
        Saldo = c.Saldo,
        Ativa = c.Ativa,
        DataAbertura = c.DataAbertura,
        UsuarioId = c.UsuarioId
    };
}
