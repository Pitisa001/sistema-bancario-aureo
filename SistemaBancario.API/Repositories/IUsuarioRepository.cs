using SistemaBancario.API.Models;

namespace SistemaBancario.API.Repositories;

public interface IUsuarioRepository
{
    Task<Usuario?> ObterPorEmailAsync(string email);
    Task<Usuario?> ObterPorIdAsync(int id);
    Task AdicionarAsync(Usuario usuario);
}
