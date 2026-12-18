using Microsoft.EntityFrameworkCore;
using SistemaBancario.API.Data;
using SistemaBancario.API.Models;

namespace SistemaBancario.API.Repositories;

public class ContaRepository : IContaRepository
{
    private readonly AppDbContext _context;

    public ContaRepository(AppDbContext context) => _context = context;

    public async Task<IEnumerable<Conta>> ListarTodasAsync() =>
        await _context.Contas.AsNoTracking().OrderBy(c => c.Id).ToListAsync();

    public async Task<IEnumerable<Conta>> ListarPorUsuarioAsync(int usuarioId) =>
        await _context.Contas.AsNoTracking()
            .Where(c => c.UsuarioId == usuarioId)
            .OrderBy(c => c.Id)
            .ToListAsync();

    public async Task<Conta?> ObterPorIdAsync(int id) =>
        await _context.Contas.FirstOrDefaultAsync(c => c.Id == id);

    public async Task<bool> ExisteNumeroContaAsync(string numeroConta) =>
        await _context.Contas.AnyAsync(c => c.NumeroConta == numeroConta);

    public async Task<bool> TemTransacoesAsync(int contaId) =>
        await _context.Transacoes.AnyAsync(t => t.ContaId == contaId);

    public async Task AdicionarAsync(Conta conta)
    {
        _context.Contas.Add(conta);
        await _context.SaveChangesAsync();
    }

    public async Task AtualizarAsync(Conta conta)
    {
        _context.Contas.Update(conta);
        await _context.SaveChangesAsync();
    }

}
