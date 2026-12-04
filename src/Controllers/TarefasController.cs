using Sprint3.Services;
using Sprint3.DTOs;
using Sprint3.Repositories;
using Sprint3.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Sprint3.Controllers;

[ApiController]
[Authorize]
[Route("api/tarefas")]
[Produces("application/json")]
[ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
public class TarefasController : ControllerBase
{
    private readonly ITarefaService _service;
    public TarefasController(ITarefaService service) => _service = service;

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<List<TarefaRespostaDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public Task<IActionResult> Listar([FromQuery] TarefaFiltroDto filtro) => ListarComFiltro(filtro);

    [HttpGet("pendentes")]
    [ProducesResponseType(typeof(ApiResponse<List<TarefaRespostaDto>>), StatusCodes.Status200OK)]
    public Task<IActionResult> Pendentes([FromQuery] TarefaFiltroDto filtro)
    { filtro.Status = StatusTarefa.Pendente; return ListarComFiltro(filtro); }

    [HttpGet("em-andamento")]
    [ProducesResponseType(typeof(ApiResponse<List<TarefaRespostaDto>>), StatusCodes.Status200OK)]
    public Task<IActionResult> EmAndamento([FromQuery] TarefaFiltroDto filtro)
    { filtro.Status = StatusTarefa.EmAndamento; return ListarComFiltro(filtro); }

    [HttpGet("concluidas")]
    [ProducesResponseType(typeof(ApiResponse<List<TarefaRespostaDto>>), StatusCodes.Status200OK)]
    public Task<IActionResult> Concluidas([FromQuery] TarefaFiltroDto filtro)
    { filtro.Status = StatusTarefa.Concluida; return ListarComFiltro(filtro); }

    [HttpGet("canceladas")]
    [ProducesResponseType(typeof(ApiResponse<List<TarefaRespostaDto>>), StatusCodes.Status200OK)]
    public Task<IActionResult> Canceladas([FromQuery] TarefaFiltroDto filtro)
    { filtro.Status = StatusTarefa.Cancelada; return ListarComFiltro(filtro); }

    [HttpGet("atrasadas")]
    [ProducesResponseType(typeof(ApiResponse<List<TarefaRespostaDto>>), StatusCodes.Status200OK)]
    public Task<IActionResult> Atrasadas([FromQuery] TarefaFiltroDto filtro)
    { filtro.Atrasadas = true; return ListarComFiltro(filtro); }

    [HttpGet("vencimento-proximo")]
    [ProducesResponseType(typeof(ApiResponse<List<TarefaRespostaDto>>), StatusCodes.Status200OK)]
    public Task<IActionResult> VencimentoProximo([FromQuery] TarefaFiltroDto filtro)
    { filtro.VencimentoProximo = true; return ListarComFiltro(filtro); }

    [HttpGet("resumo")]
    [ProducesResponseType(typeof(ApiResponse<TarefaResumoDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Resumo()
        => Ok(ApiResponse<TarefaResumoDto>.Ok(await _service.ObterResumoAsync(User.ObterUsuarioId())));

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<TarefaRespostaDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Obter(int id)
        => Ok(ApiResponse<TarefaRespostaDto>.Ok(await _service.ObterAsync(User.ObterUsuarioId(), id)));

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<TarefaRespostaDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Criar([FromBody] TarefaCriarDto dto)
    {
        var criada = await _service.CriarAsync(User.ObterUsuarioId(), dto);
        return CreatedAtAction(nameof(Obter), new { id = criada.Id },
            ApiResponse<TarefaRespostaDto>.Ok(criada, "Tarefa criada com sucesso."));
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<TarefaRespostaDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Atualizar(int id, [FromBody] TarefaAtualizarDto dto)
        => Ok(ApiResponse<TarefaRespostaDto>.Ok(
            await _service.AtualizarAsync(User.ObterUsuarioId(), id, dto), "Tarefa atualizada com sucesso."));

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Excluir(int id)
    {
        await _service.ExcluirAsync(User.ObterUsuarioId(), id);
        return NoContent();
    }

    [HttpPatch("{id:int}/status")]
    [ProducesResponseType(typeof(ApiResponse<TarefaRespostaDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> AlterarStatus(int id, [FromBody] TarefaStatusDto dto)
        => Ok(ApiResponse<TarefaRespostaDto>.Ok(
            await _service.AlterarStatusAsync(User.ObterUsuarioId(), id, dto.Status!.Value), "Status atualizado com sucesso."));

    [HttpPatch("{id:int}/prioridade")]
    [ProducesResponseType(typeof(ApiResponse<TarefaRespostaDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AlterarPrioridade(int id, [FromBody] TarefaPrioridadeDto dto)
        => Ok(ApiResponse<TarefaRespostaDto>.Ok(
            await _service.AlterarPrioridadeAsync(User.ObterUsuarioId(), id, dto.Prioridade!.Value), "Prioridade atualizada com sucesso."));

    [HttpPatch("{id:int}/concluir")]
    [ProducesResponseType(typeof(ApiResponse<TarefaRespostaDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Concluir(int id)
        => Ok(ApiResponse<TarefaRespostaDto>.Ok(
            await _service.ConcluirAsync(User.ObterUsuarioId(), id), "Tarefa concluída com sucesso."));

    [HttpPatch("{id:int}/reabrir")]
    [ProducesResponseType(typeof(ApiResponse<TarefaRespostaDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Reabrir(int id)
        => Ok(ApiResponse<TarefaRespostaDto>.Ok(
            await _service.ReabrirAsync(User.ObterUsuarioId(), id), "Tarefa reaberta com sucesso."));

    private async Task<IActionResult> ListarComFiltro(TarefaFiltroDto filtro)
        => Ok(ApiResponse<List<TarefaRespostaDto>>.Ok(await _service.ListarAsync(User.ObterUsuarioId(), filtro)));
}
