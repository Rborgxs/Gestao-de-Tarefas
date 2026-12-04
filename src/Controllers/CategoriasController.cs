using Sprint3.DTOs;
using Sprint3.Repositories;
using Sprint3.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Sprint3.Controllers;

[ApiController]
[Authorize]
[Route("api/categorias")]
[Produces("application/json")]
[ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
public class CategoriasController : ControllerBase
{
    private readonly ICategoriaService _service;
    public CategoriasController(ICategoriaService service) => _service = service;

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<List<CategoriaRespostaDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar([FromQuery] bool? ativo)
        => Ok(ApiResponse<List<CategoriaRespostaDto>>.Ok(await _service.ListarAsync(ativo)));

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<CategoriaRespostaDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Obter(int id)
        => Ok(ApiResponse<CategoriaRespostaDto>.Ok(await _service.ObterAsync(id)));

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<CategoriaRespostaDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Criar([FromBody] CategoriaCriarDto dto)
    {
        var criada = await _service.CriarAsync(dto);
        return CreatedAtAction(nameof(Obter), new { id = criada.Id },
            ApiResponse<CategoriaRespostaDto>.Ok(criada, "Categoria criada com sucesso."));
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<CategoriaRespostaDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Atualizar(int id, [FromBody] CategoriaAtualizarDto dto)
        => Ok(ApiResponse<CategoriaRespostaDto>.Ok(await _service.AtualizarAsync(id, dto), "Categoria atualizada com sucesso."));

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Excluir(int id)
    {
        await _service.ExcluirAsync(id);
        return NoContent();
    }

    [HttpPatch("{id:int}/ativar")]
    [ProducesResponseType(typeof(ApiResponse<CategoriaRespostaDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Ativar(int id, [FromBody] CategoriaAtivarDto dto)
    {
        var categoria = await _service.DefinirAtivoAsync(id, dto.Ativo!.Value);
        return Ok(ApiResponse<CategoriaRespostaDto>.Ok(categoria,
            categoria.Ativo ? "Categoria ativada." : "Categoria desativada."));
    }
}
