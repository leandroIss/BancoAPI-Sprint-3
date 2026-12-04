namespace BancoApi.Models;

public class Transacao
{
    public int Id { get; set; }
    public TipoTransacao Tipo { get; set; }
    public decimal Valor { get; set; }
    public decimal Taxa { get; set; }
    public decimal SaldoApos { get; set; }
    public DateTime DataHora { get; set; } = DateTime.Now;

    public int ContaId { get; set; }
    public Conta? Conta { get; set; }
}
