using SistemaBancario.API.DTOs;

namespace SistemaBancario.API.Services;

public interface IAuthService
{
    Task<AuthResponseDto> RegistrarAsync(RegistroDto dto);
    Task<AuthResponseDto> LoginAsync(LoginDto dto);
}
