using System.Globalization;
using BancoApi.DTOs;
using BancoApi.Exceptions;
using BancoApi.Models;
using BancoApi.Repositories;

namespace BancoApi.Services;

public class ContaService : IContaService
{
    private readonly IContaRepository _contas;
    private readonly ITransacaoRepository _transacoes;
    private readonly IUsuarioRepository _usuarios;

    public ContaService(IContaRepository contas, ITransacaoRepository transacoes, IUsuarioRepository usuarios)
    {
        _contas = contas;
        _transacoes = transacoes;
        _usuarios = usuarios;
    }

    public async Task<List<ContaDto>> ListarAsync(int usuarioId, bool admin)
    {
        var lista = admin
            ? await _contas.ListarTodasAsync()
            : await _contas.ListarPorUsuarioAsync(usuarioId);

        return lista.Select(c => c.ToDto()).ToList();
    }

    public async Task<ContaDto> ObterAsync(int contaId, int usuarioId, bool admin)
    {
        var conta = await ObterContaComAcessoAsync(contaId, usuarioId, admin, apenasDono: false);
        return conta.ToDto();
    }

    public async Task<ContaDto> CriarAsync(int usuarioId, CriarContaDto dto)
    {
        var usuario = await _usuarios.ObterPorIdAsync(usuarioId)
            ?? throw new NaoAutenticadoException("Usuário do token não existe mais.");

        var conta = new Conta
        {
            Numero = await GerarNumeroAsync(),
            TipoConta = dto.TipoConta,
            Saldo = 0m,
            UsuarioId = usuario.Id,
            Usuario = usuario
        };

        await _contas.AdicionarAsync(conta);
        return conta.ToDto();
    }

    public async Task<ContaDto> AtualizarAsync(int contaId, int usuarioId, bool admin, AtualizarContaDto dto)
    {
        var conta = await ObterContaComAcessoAsync(contaId, usuarioId, admin, apenasDono: false);
        conta.TipoConta = dto.TipoConta;
        await _contas.AtualizarAsync(conta);
        return conta.ToDto();
    }

    public async Task RemoverAsync(int contaId, int usuarioId, bool admin)
    {
        var conta = await ObterContaComAcessoAsync(contaId, usuarioId, admin, apenasDono: false);

        if (conta.Saldo != 0m)
            throw new RegraNegocioException("Só é possível encerrar uma conta com saldo zerado.");

        await _contas.RemoverAsync(conta);
    }

    public async Task<TransacaoDto> DepositarAsync(int contaId, int usuarioId, decimal valor)
    {
        ValidarValor(valor);
        var conta = await ObterContaComAcessoAsync(contaId, usuarioId, admin: false, apenasDono: true);

        conta.Saldo += valor;

        var transacao = new Transacao
        {
            ContaId = conta.Id,
            Tipo = TipoTransacao.Deposito,
            Valor = valor,
            Taxa = 0m,
            SaldoApos = conta.Saldo,
            DataHora = DateTime.Now
        };

        await _contas.RegistrarOperacaoAsync(conta, transacao);
        return transacao.ToDto();
    }

    public async Task<TransacaoDto> SacarAsync(int contaId, int usuarioId, decimal valor)
    {
        ValidarValor(valor);
        var conta = await ObterContaComAcessoAsync(contaId, usuarioId, admin: false, apenasDono: true);

        var taxa = TaxaSaque.Calcular(conta.TipoConta, valor);
        var total = valor + taxa;

        if (total > conta.Saldo)
            throw new RegraNegocioException(
                $"Saldo insuficiente. O saque exige {Brl(total)} (valor {Brl(valor)} + taxa {Brl(taxa)}) e o saldo é {Brl(conta.Saldo)}.");

        conta.Saldo -= total;

        var transacao = new Transacao
        {
            ContaId = conta.Id,
            Tipo = TipoTransacao.Saque,
            Valor = valor,
            Taxa = taxa,
            SaldoApos = conta.Saldo,
            DataHora = DateTime.Now
        };

        await _contas.RegistrarOperacaoAsync(conta, transacao);
        return transacao.ToDto();
    }

    public async Task<List<TransacaoDto>> ExtratoAsync(int contaId, int usuarioId, bool admin)
    {
        var conta = await ObterContaComAcessoAsync(contaId, usuarioId, admin, apenasDono: false);
        var lista = await _transacoes.ListarPorContaAsync(conta.Id);
        return lista.Select(t => t.ToDto()).ToList();
    }

    // ----- auxiliares -----

    /// <summary>
    /// Busca a conta e confere se o usuario pode acessa-la.
    /// Cliente so acessa a propria conta. Admin pode consultar qualquer uma,
    /// mas movimentar saldo (apenasDono) e sempre exclusivo do titular.
    /// </summary>
    private async Task<Conta> ObterContaComAcessoAsync(int contaId, int usuarioId, bool admin, bool apenasDono)
    {
        var conta = await _contas.ObterPorIdAsync(contaId)
            ?? throw new NaoEncontradoException($"Conta {contaId} não encontrada.");

        var ehDono = conta.UsuarioId == usuarioId;

        if (apenasDono ? !ehDono : !(ehDono || admin))
            throw new AcessoNegadoException("Você não tem permissão para acessar esta conta.");

        return conta;
    }

    private static string Brl(decimal valor) =>
        valor.ToString("C2", new CultureInfo("pt-BR"));

    private static void ValidarValor(decimal valor)
    {
        if (valor <= 0m)
            throw new RegraNegocioException("O valor deve ser maior que zero.");

        if (decimal.Round(valor, 2) != valor)
            throw new RegraNegocioException("O valor deve ter no máximo 2 casas decimais.");
    }

    private async Task<string> GerarNumeroAsync()
    {
        string numero;
        do
        {
            numero = Random.Shared.Next(10_000_000, 99_999_999).ToString();
        }
        while (await _contas.ExisteNumeroAsync(numero));

        return numero;
    }
}
