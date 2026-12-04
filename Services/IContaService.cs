using BancoApi.DTOs;

namespace BancoApi.Services;

public interface IContaService
{
    Task<List<ContaDto>> ListarAsync(int usuarioId, bool admin);
    Task<ContaDto> ObterAsync(int contaId, int usuarioId, bool admin);
    Task<ContaDto> CriarAsync(int usuarioId, CriarContaDto dto);
    Task<ContaDto> AtualizarAsync(int contaId, int usuarioId, bool admin, AtualizarContaDto dto);
    Task RemoverAsync(int contaId, int usuarioId, bool admin);
    Task<TransacaoDto> DepositarAsync(int contaId, int usuarioId, decimal valor);
    Task<TransacaoDto> SacarAsync(int contaId, int usuarioId, decimal valor);
    Task<List<TransacaoDto>> ExtratoAsync(int contaId, int usuarioId, bool admin);
}
