using BancoApi.Models;

namespace BancoApi.Services;

public interface ITokenService
{
    (string Token, DateTime ExpiraEm) Gerar(Usuario usuario);
}
