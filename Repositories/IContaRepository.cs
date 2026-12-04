using BancoApi.Models;

namespace BancoApi.Repositories;

public interface IContaRepository
{
    Task<Conta?> ObterPorIdAsync(int id);
    Task<List<Conta>> ListarPorUsuarioAsync(int usuarioId);
    Task<List<Conta>> ListarTodasAsync();
    Task<bool> ExisteNumeroAsync(string numero);
    Task AdicionarAsync(Conta conta);
    Task AtualizarAsync(Conta conta);
    Task RemoverAsync(Conta conta);

    /// <summary>Grava a transacao e o novo saldo da conta no mesmo SaveChanges (atomico).</summary>
    Task RegistrarOperacaoAsync(Conta conta, Transacao transacao);
}
