using BancoApi.DTOs;

namespace BancoApi.Services;

public interface IAuthService
{
    Task<UsuarioDto> RegistrarAsync(RegistrarUsuarioDto dto);
    Task<TokenDto> LoginAsync(LoginDto dto);
}
