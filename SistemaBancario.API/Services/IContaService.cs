using SistemaBancario.API.DTOs;

namespace SistemaBancario.API.Services;

public interface IContaService
{
    Task<IEnumerable<ContaResponseDto>> ListarAsync(int usuarioId, string role);
    Task<ContaResponseDto> ObterPorIdAsync(int id, int usuarioId, string role);
    Task<ContaResponseDto> CriarAsync(CriarContaDto dto, int usuarioId);
    Task<ContaResponseDto> AtualizarAsync(int id, AtualizarContaDto dto, int usuarioId, string role);
    Task RemoverAsync(int id, int usuarioId, string role);
}
