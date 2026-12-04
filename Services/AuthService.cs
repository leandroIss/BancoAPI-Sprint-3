using BancoApi.DTOs;
using BancoApi.Exceptions;
using BancoApi.Models;
using BancoApi.Repositories;

namespace BancoApi.Services;

public class AuthService : IAuthService
{
    private readonly IUsuarioRepository _usuarios;
    private readonly ITokenService _tokens;

    public AuthService(IUsuarioRepository usuarios, ITokenService tokens)
    {
        _usuarios = usuarios;
        _tokens = tokens;
    }

    public async Task<UsuarioDto> RegistrarAsync(RegistrarUsuarioDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();

        if (await _usuarios.ExisteEmailAsync(email))
            throw new ConflitoException("Já existe um usuário cadastrado com este e-mail.");

        var usuario = new Usuario
        {
            Nome = dto.Nome.Trim(),
            Email = email,
            SenhaHash = BCrypt.Net.BCrypt.HashPassword(dto.Senha),
            Perfil = Perfil.Cliente // auto-cadastro sempre cria Cliente
        };

        await _usuarios.AdicionarAsync(usuario);
        return usuario.ToDto();
    }

    public async Task<TokenDto> LoginAsync(LoginDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        var usuario = await _usuarios.ObterPorEmailAsync(email);

        // Mesma mensagem para e-mail inexistente e senha errada (nao revela qual falhou).
        if (usuario is null || !BCrypt.Net.BCrypt.Verify(dto.Senha, usuario.SenhaHash))
            throw new NaoAutenticadoException("E-mail ou senha inválidos.");

        var (token, expiraEm) = _tokens.Gerar(usuario);
        return new TokenDto(token, expiraEm, usuario.Nome, usuario.Perfil);
    }
}
