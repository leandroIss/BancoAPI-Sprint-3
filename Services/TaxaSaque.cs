using BancoApi.Models;

namespace BancoApi.Services;

/// <summary>Regra de taxa de saque conforme o tipo da conta.</summary>
public static class TaxaSaque
{
    public const decimal FixaCorrente = 2.50m;          // R$ 2,50 por saque
    public const decimal PercentualEmpresarial = 0.015m; // 1,5% do valor sacado

    public static decimal Calcular(TipoConta tipo, decimal valor) => tipo switch
    {
        TipoConta.Corrente => FixaCorrente,
        TipoConta.Empresarial => Math.Round(valor * PercentualEmpresarial, 2, MidpointRounding.AwayFromZero),
        _ => 0m // Poupanca: isenta
    };
}
