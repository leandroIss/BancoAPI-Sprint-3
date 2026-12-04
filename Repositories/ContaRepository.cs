using BancoApi.Data;
using BancoApi.Models;
using Microsoft.EntityFrameworkCore;

namespace BancoApi.Repositories;

public class ContaRepository : IContaRepository
{
    private readonly AppDbContext _context;

    public ContaRepository(AppDbContext context) => _context = context;

    public Task<Conta?> ObterPorIdAsync(int id) =>
        _context.Contas.Include(c => c.Usuario).FirstOrDefaultAsync(c => c.Id == id);

    public Task<List<Conta>> ListarPorUsuarioAsync(int usuarioId) =>
        _context.Contas.Include(c => c.Usuario)
            .Where(c => c.UsuarioId == usuarioId)
            .OrderBy(c => c.Id)
            .ToListAsync();

    public Task<List<Conta>> ListarTodasAsync() =>
        _context.Contas.Include(c => c.Usuario)
            .OrderBy(c => c.Id)
            .ToListAsync();

    public Task<bool> ExisteNumeroAsync(string numero) =>
        _context.Contas.AnyAsync(c => c.Numero == numero);

    public async Task AdicionarAsync(Conta conta)
    {
        _context.Contas.Add(conta);
        await _context.SaveChangesAsync();
    }

    // A entidade ja esta rastreada pelo DbContext, entao basta salvar.
    public Task AtualizarAsync(Conta conta) => _context.SaveChangesAsync();

    public async Task RemoverAsync(Conta conta)
    {
        _context.Contas.Remove(conta);
        await _context.SaveChangesAsync();
    }

    public async Task RegistrarOperacaoAsync(Conta conta, Transacao transacao)
    {
        _context.Transacoes.Add(transacao);
        await _context.SaveChangesAsync();
    }
}
