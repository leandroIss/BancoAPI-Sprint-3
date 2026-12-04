using BancoApi.Data;
using BancoApi.Models;
using Microsoft.EntityFrameworkCore;

namespace BancoApi.Repositories;

public class TransacaoRepository : ITransacaoRepository
{
    private readonly AppDbContext _context;

    public TransacaoRepository(AppDbContext context) => _context = context;

    public Task<List<Transacao>> ListarPorContaAsync(int contaId) =>
        _context.Transacoes
            .AsNoTracking()
            .Where(t => t.ContaId == contaId)
            .OrderByDescending(t => t.DataHora)
            .ThenByDescending(t => t.Id)
            .Take(200)
            .ToListAsync();
}
