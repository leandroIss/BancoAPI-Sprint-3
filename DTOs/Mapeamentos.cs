using BancoApi.Models;

namespace BancoApi.DTOs;

/// <summary>Mapeamento manual entre entidades (Models) e DTOs.</summary>
public static class Mapeamentos
{
    public static UsuarioDto ToDto(this Usuario u) =>
        new(u.Id, u.Nome, u.Email, u.Perfil);

    public static ContaDto ToDto(this Conta c) =>
        new(c.Id, c.Numero, c.TipoConta, c.Saldo, c.DataCriacao, c.UsuarioId, c.Usuario?.Nome ?? string.Empty);

    public static TransacaoDto ToDto(this Transacao t) =>
        new(t.Id, t.ContaId, t.Tipo, t.Valor, t.Taxa, t.SaldoApos, t.DataHora);
}
