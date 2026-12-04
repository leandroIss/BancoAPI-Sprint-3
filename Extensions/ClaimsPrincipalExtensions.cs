using System.Security.Claims;
using BancoApi.Exceptions;
using BancoApi.Models;

namespace BancoApi.Extensions;

public static class ClaimsPrincipalExtensions
{
    /// <summary>Le o Id do usuario a partir da claim "sub" do JWT.</summary>
    public static int ObterUsuarioId(this ClaimsPrincipal user)
    {
        var valor = user.FindFirst("sub")?.Value;
        return int.TryParse(valor, out var id)
            ? id
            : throw new NaoAutenticadoException("Token inválido.");
    }

    public static bool EhAdmin(this ClaimsPrincipal user) =>
        user.IsInRole(nameof(Perfil.Admin));
}
