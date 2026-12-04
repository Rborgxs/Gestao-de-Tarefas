using Sprint3.Data;
using Sprint3.DTOs;
using Sprint3.Repositories;
using Sprint3.Services;
using Sprint3.Models;
using Microsoft.EntityFrameworkCore;

namespace Sprint3.Repositories;

public class TarefaRepository : ITarefaRepository
{
    private readonly AppDbContext _db;
    public TarefaRepository(AppDbContext db) => _db = db;

    public Task<Tarefa?> ObterPorIdAsync(int id) =>
        _db.Tarefas.Include(t => t.Categoria).FirstOrDefaultAsync(t => t.Id == id);

    public async Task<List<Tarefa>> ListarAsync(int usuarioId, TarefaFiltroDto f, DateTime agora)
    {
        IQueryable<Tarefa> q = _db.Tarefas
            .AsNoTracking()
            .Include(t => t.Categoria)
            .Where(t => t.UsuarioId == usuarioId);

        if (!string.IsNullOrWhiteSpace(f.Titulo))
        {
            var titulo = f.Titulo.Trim();
            q = q.Where(t => t.Titulo.Contains(titulo));
        }

        if (!string.IsNullOrWhiteSpace(f.Descricao))
        {
            var texto = f.Descricao.Trim();
            q = q.Where(t => t.Descricao != null && t.Descricao.Contains(texto));
        }

        if (f.CategoriaId.HasValue)
            q = q.Where(t => t.CategoriaId == f.CategoriaId.Value);

        if (f.Prioridade.HasValue)
            q = q.Where(t => t.Prioridade == f.Prioridade.Value);

        if (f.Status.HasValue)
            q = q.Where(t => t.Status == f.Status.Value);

        if (f.CriadaDe.HasValue)
            q = q.Where(t => t.DataCriacao >= f.CriadaDe.Value);
        if (f.CriadaAte.HasValue)
        {
            var limite = LimiteSuperior(f.CriadaAte.Value);
            q = q.Where(t => t.DataCriacao < limite);
        }

        if (f.VenceDe.HasValue)
            q = q.Where(t => t.DataVencimento != null && t.DataVencimento >= f.VenceDe.Value);
        if (f.VenceAte.HasValue)
        {
            var limite = LimiteSuperior(f.VenceAte.Value);
            q = q.Where(t => t.DataVencimento != null && t.DataVencimento < limite);
        }

        if (f.Atrasadas == true)
            q = q.Where(t => t.DataVencimento != null && t.DataVencimento < agora &&
                             (t.Status == StatusTarefa.Pendente || t.Status == StatusTarefa.EmAndamento));

        if (f.VencimentoProximo == true)
        {
            var fim = agora.AddDays(f.DiasVencimentoProximo);
            q = q.Where(t => t.DataVencimento != null && t.DataVencimento >= agora && t.DataVencimento <= fim &&
                             (t.Status == StatusTarefa.Pendente || t.Status == StatusTarefa.EmAndamento));
        }

        return await q.OrderByDescending(t => t.DataCriacao).ToListAsync();
    }

    public async Task<Tarefa> AdicionarAsync(Tarefa tarefa)
    {
        _db.Tarefas.Add(tarefa);
        await _db.SaveChangesAsync();
        return tarefa;
    }

    public async Task AtualizarAsync(Tarefa tarefa) => await _db.SaveChangesAsync();

    public async Task RemoverAsync(Tarefa tarefa)
    {
        _db.Tarefas.Remove(tarefa);
        await _db.SaveChangesAsync();
    }

    private static DateTime LimiteSuperior(DateTime valor) =>
        valor.TimeOfDay == TimeSpan.Zero ? valor.Date.AddDays(1) : valor;
}
