using Sprint3.Services;
using Sprint3.DTOs;
using Sprint3.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Sprint3.Controllers;

[ApiController]
[Route("api/usuarios")]
[Produces("application/json")]
public class UsuariosController : ControllerBase
{
    private readonly IAuthService _auth;
    public UsuariosController(IAuthService auth) => _auth = auth;

    [HttpPost]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<UsuarioRespostaDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Cadastrar([FromBody] UsuarioCadastroDto dto)
    {
        var usuario = await _auth.RegistrarAsync(dto);
        return CreatedAtAction(nameof(ObterMeuPerfil), null,
            ApiResponse<UsuarioRespostaDto>.Ok(usuario, "Usuário cadastrado com sucesso."));
    }

    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<UsuarioRespostaDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ObterMeuPerfil()
    {
        var usuario = await _auth.ObterUsuarioAsync(User.ObterUsuarioId());
        return Ok(ApiResponse<UsuarioRespostaDto>.Ok(usuario));
    }
}
