using Sprint3.DTOs;
using Sprint3.Models;

namespace Sprint3.Repositories;

public interface IUsuarioRepository
{
    Task<Usuario?> ObterPorIdAsync(int id);
    Task<Usuario?> ObterPorEmailAsync(string email);
    Task<bool> EmailExisteAsync(string email);
    Task<Usuario> AdicionarAsync(Usuario usuario);
}

public interface ICategoriaRepository
{
    Task<List<Categoria>> ListarAsync(bool? apenasAtivas);
    Task<Categoria?> ObterPorIdAsync(int id);
    Task<Categoria?> ObterPorCodigoAsync(string codigo);
    Task<bool> PossuiTarefasAsync(int categoriaId);
    Task<Categoria> AdicionarAsync(Categoria categoria);
    Task AtualizarAsync(Categoria categoria);
    Task RemoverAsync(Categoria categoria);
}

public interface ITarefaRepository
{
    Task<Tarefa?> ObterPorIdAsync(int id);

    Task<List<Tarefa>> ListarAsync(int usuarioId, TarefaFiltroDto filtro, DateTime agora);

    Task<Tarefa> AdicionarAsync(Tarefa tarefa);
    Task AtualizarAsync(Tarefa tarefa);
    Task RemoverAsync(Tarefa tarefa);
}
