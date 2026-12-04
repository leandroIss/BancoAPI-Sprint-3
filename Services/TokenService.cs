using System.Security.Claims;
using System.Text;
using BancoApi.Models;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace BancoApi.Services;

public class TokenService : ITokenService
{
    private readonly IConfiguration _config;

    public TokenService(IConfiguration config) => _config = config;

    public (string Token, DateTime ExpiraEm) Gerar(Usuario usuario)
    {
        var jwt = _config.GetSection("Jwt");
        var chave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Key"]!));
        var minutos = int.TryParse(jwt["ExpiraMinutos"], out var m) ? m : 60;
        var expira = DateTime.UtcNow.AddMinutes(minutos);

        // Claims: "sub" guarda o Id do usuario, "role" guarda o perfil.
        var descriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim("sub", usuario.Id.ToString()),
                new Claim("email", usuario.Email),
                new Claim("name", usuario.Nome),
                new Claim("role", usuario.Perfil.ToString())
            }),
            Expires = expira,
            Issuer = jwt["Issuer"],
            Audience = jwt["Audience"],
            SigningCredentials = new SigningCredentials(chave, SecurityAlgorithms.HmacSha256)
        };

        var token = new JsonWebTokenHandler().CreateToken(descriptor);
        return (token, expira);
    }
}
