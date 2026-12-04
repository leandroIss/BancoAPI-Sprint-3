namespace BancoApi.Models;

public class Conta
{
    public int Id { get; set; }
    public string Numero { get; set; } = string.Empty;
    public TipoConta TipoConta { get; set; }
    public decimal Saldo { get; set; }
    public DateTime DataCriacao { get; set; } = DateTime.Now;

    public int UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }

    public ICollection<Transacao> Transacoes { get; set; } = new List<Transacao>();
}
