using Sprint3.Models;

namespace Sprint3.DTOs;

public static class Mapeamentos
{
    public static UsuarioRespostaDto ParaResposta(this Usuario u) => new()
    {
        Id = u.Id, Nome = u.Nome, Email = u.Email, Ativo = u.Ativo, DataCriacao = u.DataCriacao
    };

    public static CategoriaRespostaDto ParaResposta(this Categoria c) => new()
    {
        Id = c.Id, Nome = c.Nome, Descricao = c.Descricao, Codigo = c.Codigo,
        Cor = c.Cor, Ativo = c.Ativo, DataCriacao = c.DataCriacao
    };

    public static TarefaRespostaDto ParaResposta(this Tarefa t, DateTime agora) => new()
    {
        Id = t.Id, Titulo = t.Titulo, Descricao = t.Descricao,
        Prioridade = t.Prioridade, Status = t.Status,
        DataCriacao = t.DataCriacao, DataAtualizacao = t.DataAtualizacao,
        DataInicio = t.DataInicio, DataVencimento = t.DataVencimento, DataConclusao = t.DataConclusao,
        CategoriaId = t.CategoriaId, CategoriaNome = t.Categoria?.Nome, CategoriaCor = t.Categoria?.Cor,
        UsuarioId = t.UsuarioId,
        Atrasada = EstaAtrasada(t, agora)
    };

    public static bool EstaAtrasada(Tarefa t, DateTime agora) =>
        t.DataVencimento.HasValue && t.DataVencimento.Value < agora &&
        (t.Status == StatusTarefa.Pendente || t.Status == StatusTarefa.EmAndamento);
}
