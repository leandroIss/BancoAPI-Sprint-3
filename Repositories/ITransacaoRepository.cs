using BancoApi.Models;

namespace BancoApi.Repositories;

public interface ITransacaoRepository
{
    Task<List<Transacao>> ListarPorContaAsync(int contaId);
}
