using SistemaBancario.API.Models;

namespace SistemaBancario.API.Repositories;

public interface IContaRepository
{
    Task<IEnumerable<Conta>> ListarTodasAsync();
    Task<IEnumerable<Conta>> ListarPorUsuarioAsync(int usuarioId);
    Task<Conta?> ObterPorIdAsync(int id);
    Task<bool> ExisteNumeroContaAsync(string numeroConta);
    Task<bool> TemTransacoesAsync(int contaId);
    Task AdicionarAsync(Conta conta);
    Task AtualizarAsync(Conta conta);
}
