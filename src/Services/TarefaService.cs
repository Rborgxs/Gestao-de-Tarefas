using Sprint3.DTOs;
using Sprint3.Services;
using Sprint3.Repositories;
using Sprint3.Models;

namespace Sprint3.Services;

public class TarefaService : ITarefaService
{
    private readonly ITarefaRepository _tarefas;
    private readonly ICategoriaRepository _categorias;
    private readonly IUsuarioRepository _usuarios;

    public TarefaService(ITarefaRepository tarefas, ICategoriaRepository categorias, IUsuarioRepository usuarios)
    {
        _tarefas = tarefas;
        _categorias = categorias;
        _usuarios = usuarios;
    }

    private static readonly Dictionary<StatusTarefa, StatusTarefa[]> Transicoes = new()
    {
        [StatusTarefa.Pendente]    = [StatusTarefa.EmAndamento, StatusTarefa.Concluida, StatusTarefa.Cancelada],
        [StatusTarefa.EmAndamento] = [StatusTarefa.Pendente, StatusTarefa.Concluida, StatusTarefa.Cancelada],
        [StatusTarefa.Concluida]   = [StatusTarefa.Pendente, StatusTarefa.EmAndamento],
        [StatusTarefa.Cancelada]   = [StatusTarefa.Pendente]
    };

    public async Task<List<TarefaRespostaDto>> ListarAsync(int usuarioId, TarefaFiltroDto filtro)
    {
        var agora = DateTime.UtcNow;
        var lista = await _tarefas.ListarAsync(usuarioId, filtro, agora);
        return lista.Select(t => t.ParaResposta(agora)).ToList();
    }

    public async Task<TarefaResumoDto> ObterResumoAsync(int usuarioId)
    {
        var agora = DateTime.UtcNow;
        var todas = await _tarefas.ListarAsync(usuarioId, new TarefaFiltroDto(), agora);
        var limite = agora.AddDays(7);

        return new TarefaResumoDto
        {
            Total = todas.Count,
            Pendentes = todas.Count(t => t.Status == StatusTarefa.Pendente),
            EmAndamento = todas.Count(t => t.Status == StatusTarefa.EmAndamento),
            Concluidas = todas.Count(t => t.Status == StatusTarefa.Concluida),
            Canceladas = todas.Count(t => t.Status == StatusTarefa.Cancelada),
            Atrasadas = todas.Count(t => Mapeamentos.EstaAtrasada(t, agora)),
            VencimentoProximo = todas.Count(t =>
                t.DataVencimento.HasValue && t.DataVencimento >= agora && t.DataVencimento <= limite &&
                (t.Status == StatusTarefa.Pendente || t.Status == StatusTarefa.EmAndamento))
        };
    }

    public async Task<TarefaRespostaDto> ObterAsync(int usuarioId, int id) =>
        (await ObterDoUsuarioAsync(usuarioId, id)).ParaResposta(DateTime.UtcNow);

    public async Task<TarefaRespostaDto> CriarAsync(int usuarioId, TarefaCriarDto dto)
    {
        var usuario = await _usuarios.ObterPorIdAsync(usuarioId)
                      ?? throw new NaoEncontradoException("Usuário não encontrado.");
        if (!usuario.Ativo) throw new AcessoNegadoException("Usuário inativo.");

        var inicio = DataUtil.ParaUtc(dto.DataInicio);
        var vencimento = DataUtil.ParaUtc(dto.DataVencimento);
        ValidarDatas(inicio, vencimento);

        await ValidarCategoriaAtivaAsync(dto.CategoriaId!.Value);

        var agora = DateTime.UtcNow;
        var tarefa = new Tarefa
        {
            Titulo = dto.Titulo.Trim(),
            Descricao = string.IsNullOrWhiteSpace(dto.Descricao) ? null : dto.Descricao.Trim(),
            Prioridade = dto.Prioridade!.Value,
            Status = StatusTarefa.Pendente,
            DataCriacao = agora,
            DataAtualizacao = agora,
            DataInicio = inicio,
            DataVencimento = vencimento,
            CategoriaId = dto.CategoriaId.Value,
            UsuarioId = usuarioId
        };

        await _tarefas.AdicionarAsync(tarefa);
        return (await _tarefas.ObterPorIdAsync(tarefa.Id))!.ParaResposta(agora);
    }

    public async Task<TarefaRespostaDto> AtualizarAsync(int usuarioId, int id, TarefaAtualizarDto dto)
    {
        var tarefa = await ObterDoUsuarioAsync(usuarioId, id);

        var inicio = DataUtil.ParaUtc(dto.DataInicio);
        var vencimento = DataUtil.ParaUtc(dto.DataVencimento);
        ValidarDatas(inicio, vencimento);

        if (dto.CategoriaId!.Value != tarefa.CategoriaId)
            await ValidarCategoriaAtivaAsync(dto.CategoriaId.Value);

        var agora = DateTime.UtcNow;

        if (dto.Status!.Value != tarefa.Status)
            AplicarStatus(tarefa, dto.Status.Value, agora);

        tarefa.Titulo = dto.Titulo.Trim();
        tarefa.Descricao = string.IsNullOrWhiteSpace(dto.Descricao) ? null : dto.Descricao.Trim();
        tarefa.Prioridade = dto.Prioridade!.Value;
        tarefa.DataInicio = inicio;
        tarefa.DataVencimento = vencimento;
        tarefa.CategoriaId = dto.CategoriaId.Value;
        tarefa.DataAtualizacao = agora;

        await _tarefas.AtualizarAsync(tarefa);
        return (await _tarefas.ObterPorIdAsync(id))!.ParaResposta(agora);
    }

    public async Task ExcluirAsync(int usuarioId, int id)
    {
        var tarefa = await ObterDoUsuarioAsync(usuarioId, id);
        await _tarefas.RemoverAsync(tarefa);
    }

    public async Task<TarefaRespostaDto> AlterarStatusAsync(int usuarioId, int id, StatusTarefa status)
    {
        var tarefa = await ObterDoUsuarioAsync(usuarioId, id);
        return await SalvarMudancaStatusAsync(tarefa, status);
    }

    public async Task<TarefaRespostaDto> AlterarPrioridadeAsync(int usuarioId, int id, PrioridadeTarefa prioridade)
    {
        var tarefa = await ObterDoUsuarioAsync(usuarioId, id);
        var agora = DateTime.UtcNow;
        tarefa.Prioridade = prioridade;
        tarefa.DataAtualizacao = agora;
        await _tarefas.AtualizarAsync(tarefa);
        return tarefa.ParaResposta(agora);
    }

    public async Task<TarefaRespostaDto> ConcluirAsync(int usuarioId, int id)
    {
        var tarefa = await ObterDoUsuarioAsync(usuarioId, id);
        return await SalvarMudancaStatusAsync(tarefa, StatusTarefa.Concluida);
    }

    public async Task<TarefaRespostaDto> ReabrirAsync(int usuarioId, int id)
    {
        var tarefa = await ObterDoUsuarioAsync(usuarioId, id);

        if (tarefa.Status != StatusTarefa.Concluida)
            throw new ConflitoException("Apenas tarefas concluídas podem ser reabertas.");

        return await SalvarMudancaStatusAsync(tarefa, StatusTarefa.Pendente);
    }

    private async Task<Tarefa> ObterDoUsuarioAsync(int usuarioId, int id)
    {
        var tarefa = await _tarefas.ObterPorIdAsync(id)
                     ?? throw new NaoEncontradoException($"Tarefa {id} não encontrada.");

        if (tarefa.UsuarioId != usuarioId)
            throw new AcessoNegadoException("Você não tem permissão para acessar esta tarefa.");

        return tarefa;
    }

    private async Task<TarefaRespostaDto> SalvarMudancaStatusAsync(Tarefa tarefa, StatusTarefa novo)
    {
        var agora = DateTime.UtcNow;
        AplicarStatus(tarefa, novo, agora);
        tarefa.DataAtualizacao = agora;
        await _tarefas.AtualizarAsync(tarefa);
        return tarefa.ParaResposta(agora);
    }

    private static void AplicarStatus(Tarefa tarefa, StatusTarefa novo, DateTime agora)
    {
        if (!Enum.IsDefined(novo))
            throw new RegraNegocioException("Status inválido.");

        if (tarefa.Status == novo)
            throw new ConflitoException($"A tarefa já está com o status '{novo}'.");

        if (!Transicoes[tarefa.Status].Contains(novo))
            throw new ConflitoException($"Transição de status inválida: de '{tarefa.Status}' para '{novo}'.");

        tarefa.Status = novo;
        tarefa.DataConclusao = novo == StatusTarefa.Concluida ? agora : null;
    }

    private static void ValidarDatas(DateTime? inicio, DateTime? vencimento)
    {
        var minimo = new DateTime(2000, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var maximo = new DateTime(2100, 12, 31, 23, 59, 59, DateTimeKind.Utc);

        if ((inicio.HasValue && (inicio < minimo || inicio > maximo)) ||
            (vencimento.HasValue && (vencimento < minimo || vencimento > maximo)))
            throw new RegraNegocioException("Data inválida: use datas entre os anos 2000 e 2100.");

        if (inicio.HasValue && vencimento.HasValue && vencimento < inicio)
            throw new RegraNegocioException("A data de vencimento não pode ser anterior à data de início.");
    }

    private async Task ValidarCategoriaAtivaAsync(int categoriaId)
    {
        var categoria = await _categorias.ObterPorIdAsync(categoriaId)
                        ?? throw new NaoEncontradoException($"Categoria {categoriaId} não encontrada.");

        if (!categoria.Ativo)
            throw new RegraNegocioException("A categoria informada está inativa e não pode receber tarefas.");
    }
}
