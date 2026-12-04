using Sprint3.DTOs;
using Sprint3.Models;

namespace Sprint3.Services;

public interface IAuthService
{
    Task<UsuarioRespostaDto> RegistrarAsync(UsuarioCadastroDto dto);
    Task<LoginRespostaDto> LoginAsync(LoginDto dto);
    Task<UsuarioRespostaDto> ObterUsuarioAsync(int usuarioId);
}

public interface ITokenService
{
    (string Token, DateTime ExpiraEm) GerarToken(Usuario usuario);
}

public interface ICategoriaService
{
    Task<List<CategoriaRespostaDto>> ListarAsync(bool? apenasAtivas);
    Task<CategoriaRespostaDto> ObterAsync(int id);
    Task<CategoriaRespostaDto> CriarAsync(CategoriaCriarDto dto);
    Task<CategoriaRespostaDto> AtualizarAsync(int id, CategoriaAtualizarDto dto);
    Task ExcluirAsync(int id);
    Task<CategoriaRespostaDto> DefinirAtivoAsync(int id, bool ativo);
}

public interface ITarefaService
{
    Task<List<TarefaRespostaDto>> ListarAsync(int usuarioId, TarefaFiltroDto filtro);
    Task<TarefaResumoDto> ObterResumoAsync(int usuarioId);
    Task<TarefaRespostaDto> ObterAsync(int usuarioId, int id);
    Task<TarefaRespostaDto> CriarAsync(int usuarioId, TarefaCriarDto dto);
    Task<TarefaRespostaDto> AtualizarAsync(int usuarioId, int id, TarefaAtualizarDto dto);
    Task ExcluirAsync(int usuarioId, int id);
    Task<TarefaRespostaDto> AlterarStatusAsync(int usuarioId, int id, StatusTarefa status);
    Task<TarefaRespostaDto> AlterarPrioridadeAsync(int usuarioId, int id, PrioridadeTarefa prioridade);
    Task<TarefaRespostaDto> ConcluirAsync(int usuarioId, int id);
    Task<TarefaRespostaDto> ReabrirAsync(int usuarioId, int id);
}
