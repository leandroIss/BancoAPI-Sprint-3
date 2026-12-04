using System.ComponentModel.DataAnnotations;
using BancoApi.Models;

namespace BancoApi.DTOs;

public class CriarContaDto
{
    [EnumDataType(typeof(TipoConta), ErrorMessage = "Tipo de conta inválido. Use Corrente, Poupanca ou Empresarial.")]
    public TipoConta TipoConta { get; set; }
}

public class AtualizarContaDto
{
    [EnumDataType(typeof(TipoConta), ErrorMessage = "Tipo de conta inválido. Use Corrente, Poupanca ou Empresarial.")]
    public TipoConta TipoConta { get; set; }
}

public record ContaDto(
    int Id,
    string Numero,
    TipoConta TipoConta,
    decimal Saldo,
    DateTime DataCriacao,
    int UsuarioId,
    string Titular);
