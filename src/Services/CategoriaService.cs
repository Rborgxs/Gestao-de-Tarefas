using Sprint3.DTOs;
using Sprint3.Services;
using Sprint3.Repositories;
using Sprint3.Models;

namespace Sprint3.Services;

public class CategoriaService : ICategoriaService
{
    private const string CorPadrao = "#6c757d";
    private readonly ICategoriaRepository _categorias;

    public CategoriaService(ICategoriaRepository categorias) => _categorias = categorias;

    public async Task<List<CategoriaRespostaDto>> ListarAsync(bool? apenasAtivas)
    {
        var lista = await _categorias.ListarAsync(apenasAtivas);
        return lista.Select(c => c.ParaResposta()).ToList();
    }

    public async Task<CategoriaRespostaDto> ObterAsync(int id) =>
        (await ObterOuFalharAsync(id)).ParaResposta();

    public async Task<CategoriaRespostaDto> CriarAsync(CategoriaCriarDto dto)
    {
        var codigo = dto.Codigo.Trim().ToUpperInvariant();

        if (await _categorias.ObterPorCodigoAsync(codigo) is not null)
            throw new ConflitoException($"Já existe uma categoria com o código '{codigo}'.");

        var categoria = new Categoria
        {
            Nome = dto.Nome.Trim(),
            Descricao = string.IsNullOrWhiteSpace(dto.Descricao) ? null : dto.Descricao.Trim(),
            Codigo = codigo,
            Cor = string.IsNullOrWhiteSpace(dto.Cor) ? CorPadrao : dto.Cor,
            Ativo = true,
            DataCriacao = DateTime.UtcNow
        };

        await _categorias.AdicionarAsync(categoria);
        return categoria.ParaResposta();
    }

    public async Task<CategoriaRespostaDto> AtualizarAsync(int id, CategoriaAtualizarDto dto)
    {
        var categoria = await ObterOuFalharAsync(id);
        var codigo = dto.Codigo.Trim().ToUpperInvariant();

        var existente = await _categorias.ObterPorCodigoAsync(codigo);
        if (existente is not null && existente.Id != id)
            throw new ConflitoException($"Já existe uma categoria com o código '{codigo}'.");

        categoria.Nome = dto.Nome.Trim();
        categoria.Descricao = string.IsNullOrWhiteSpace(dto.Descricao) ? null : dto.Descricao.Trim();
        categoria.Codigo = codigo;
        categoria.Cor = string.IsNullOrWhiteSpace(dto.Cor) ? CorPadrao : dto.Cor;

        await _categorias.AtualizarAsync(categoria);
        return categoria.ParaResposta();
    }

    public async Task ExcluirAsync(int id)
    {
        var categoria = await ObterOuFalharAsync(id);

        if (await _categorias.PossuiTarefasAsync(id))
            throw new ConflitoException("Não é possível excluir a categoria porque existem tarefas associadas a ela.");

        await _categorias.RemoverAsync(categoria);
    }

    public async Task<CategoriaRespostaDto> DefinirAtivoAsync(int id, bool ativo)
    {
        var categoria = await ObterOuFalharAsync(id);
        categoria.Ativo = ativo;
        await _categorias.AtualizarAsync(categoria);
        return categoria.ParaResposta();
    }

    private async Task<Categoria> ObterOuFalharAsync(int id) =>
        await _categorias.ObterPorIdAsync(id)
        ?? throw new NaoEncontradoException($"Categoria {id} não encontrada.");
}
