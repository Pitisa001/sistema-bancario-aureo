using Microsoft.EntityFrameworkCore;
using SistemaBancario.API.Data;
using SistemaBancario.API.Models;

namespace SistemaBancario.API.Repositories;

public class TransacaoRepository : ITransacaoRepository
{
    private readonly AppDbContext _context;

    public TransacaoRepository(AppDbContext context) => _context = context;

    public async Task<IEnumerable<Transacao>> ListarPorContaAsync(int contaId) =>
        await _context.Transacoes.AsNoTracking()
            .Where(t => t.ContaId == contaId)
            .OrderByDescending(t => t.DataHora)
            .ThenByDescending(t => t.Id)
            .Take(100)
            .ToListAsync();

    public async Task AdicionarAsync(Transacao transacao)
    {
        _context.Transacoes.Add(transacao);
        await _context.SaveChangesAsync();
    }
}
