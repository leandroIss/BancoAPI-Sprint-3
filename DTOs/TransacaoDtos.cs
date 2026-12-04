using System.ComponentModel.DataAnnotations;
using BancoApi.Models;

namespace BancoApi.DTOs;

/// <summary>Corpo usado em saques e depositos. O servidor calcula taxa e saldo.</summary>
public class OperacaoDto
{
    [Required(ErrorMessage = "O valor é obrigatório.")]
    [Range(0.01, 1000000000, ErrorMessage = "O valor deve ser maior que zero.")]
    public decimal Valor { get; set; }
}

public record TransacaoDto(
    int Id,
    int ContaId,
    TipoTransacao Tipo,
    decimal Valor,
    decimal Taxa,
    decimal SaldoApos,
    DateTime DataHora);
