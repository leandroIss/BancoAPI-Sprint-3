using BancoApi.Data;
using BancoApi.Models;
using Microsoft.EntityFrameworkCore;

namespace BancoApi.Repositories;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly AppDbContext _context;

    public UsuarioRepository(AppDbContext context) => _context = context;

    public Task<Usuario?> ObterPorIdAsync(int id) =>
        _context.Usuarios.FirstOrDefaultAsync(u => u.Id == id);

    public Task<Usuario?> ObterPorEmailAsync(string email) =>
        _context.Usuarios.FirstOrDefaultAsync(u => u.Email == email);

    public Task<bool> ExisteEmailAsync(string email) =>
        _context.Usuarios.AnyAsync(u => u.Email == email);

    public async Task AdicionarAsync(Usuario usuario)
    {
        _context.Usuarios.Add(usuario);
        await _context.SaveChangesAsync();
    }
}
