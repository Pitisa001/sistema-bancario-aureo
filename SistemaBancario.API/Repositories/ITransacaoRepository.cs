using SistemaBancario.API.Models;

namespace SistemaBancario.API.Repositories;

public interface ITransacaoRepository
{
    Task<IEnumerable<Transacao>> ListarPorContaAsync(int contaId);
    Task AdicionarAsync(Transacao transacao);
}
