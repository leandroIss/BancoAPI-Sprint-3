using BancoApi.DTOs;
using BancoApi.Extensions;
using BancoApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BancoApi.Controllers;

/// <summary>Contas bancárias e suas transações. Exige token JWT.</summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
[Produces("application/json")]
public class ContasController : ControllerBase
{
    private readonly IContaService _service;

    public ContasController(IContaService service) => _service = service;

    /// <summary>Lista as contas. Cliente vê só as suas; Admin vê todas.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ContaDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IEnumerable<ContaDto>>> Listar() =>
        Ok(await _service.ListarAsync(User.ObterUsuarioId(), User.EhAdmin()));

    /// <summary>Busca uma conta pelo Id.</summary>
    /// <response code="403">A conta pertence a outro cliente.</response>
    /// <response code="404">Conta não encontrada.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ContaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ContaDto>> ObterPorId(int id) =>
        Ok(await _service.ObterAsync(id, User.ObterUsuarioId(), User.EhAdmin()));

    /// <summary>Abre uma nova conta (Corrente, Poupanca ou Empresarial) para o usuário logado.</summary>
    /// <response code="201">Conta criada com saldo zero.</response>
    /// <response code="400">Tipo de conta inválido.</response>
    [HttpPost]
    [ProducesResponseType(typeof(ContaDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ContaDto>> Criar([FromBody] CriarContaDto dto)
    {
        var conta = await _service.CriarAsync(User.ObterUsuarioId(), dto);
        return CreatedAtAction(nameof(ObterPorId), new { id = conta.Id }, conta);
    }

    /// <summary>Altera o tipo da conta.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ContaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ContaDto>> Atualizar(int id, [FromBody] AtualizarContaDto dto) =>
        Ok(await _service.AtualizarAsync(id, User.ObterUsuarioId(), User.EhAdmin(), dto));

    /// <summary>Encerra a conta. Só é permitido com saldo zerado.</summary>
    /// <response code="204">Conta removida.</response>
    /// <response code="400">Conta ainda tem saldo.</response>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Remover(int id)
    {
        await _service.RemoverAsync(id, User.ObterUsuarioId(), User.EhAdmin());
        return NoContent();
    }

    /// <summary>Deposita um valor na conta do usuário logado.</summary>
    [HttpPost("{id:int}/deposito")]
    [ProducesResponseType(typeof(TransacaoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TransacaoDto>> Depositar(int id, [FromBody] OperacaoDto dto) =>
        Ok(await _service.DepositarAsync(id, User.ObterUsuarioId(), dto.Valor));

    /// <summary>
    /// Saca um valor da conta do usuário logado. A taxa depende do tipo da conta:
    /// Corrente R$ 2,50 fixo; Empresarial 1,5% do valor; Poupança isenta.
    /// </summary>
    /// <response code="400">Saldo insuficiente (valor + taxa maior que o saldo).</response>
    [HttpPost("{id:int}/saque")]
    [ProducesResponseType(typeof(TransacaoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TransacaoDto>> Sacar(int id, [FromBody] OperacaoDto dto) =>
        Ok(await _service.SacarAsync(id, User.ObterUsuarioId(), dto.Valor));

    /// <summary>Extrato da conta (últimas 200 transações, da mais recente para a mais antiga).</summary>
    [HttpGet("{id:int}/transacoes")]
    [ProducesResponseType(typeof(IEnumerable<TransacaoDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IEnumerable<TransacaoDto>>> Extrato(int id) =>
        Ok(await _service.ExtratoAsync(id, User.ObterUsuarioId(), User.EhAdmin()));
}
