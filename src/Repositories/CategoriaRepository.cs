using Sprint3.Data;
using Sprint3.Repositories;
using Sprint3.Services;
using Sprint3.Models;
using Microsoft.EntityFrameworkCore;

namespace Sprint3.Repositories;

public class CategoriaRepository : ICategoriaRepository
{
    private readonly AppDbContext _db;
    public CategoriaRepository(AppDbContext db) => _db = db;

    public Task<List<Categoria>> ListarAsync(bool? apenasAtivas)
    {
        var consulta = _db.Categorias.AsNoTracking();
        if (apenasAtivas.HasValue)
            consulta = consulta.Where(c => c.Ativo == apenasAtivas.Value);
        return consulta.OrderBy(c => c.Nome).ToListAsync();
    }

    public Task<Categoria?> ObterPorIdAsync(int id) =>
        _db.Categorias.FirstOrDefaultAsync(c => c.Id == id);

    public Task<Categoria?> ObterPorCodigoAsync(string codigo) =>
        _db.Categorias.AsNoTracking().FirstOrDefaultAsync(c => c.Codigo == codigo);

    public Task<bool> PossuiTarefasAsync(int categoriaId) =>
        _db.Tarefas.AnyAsync(t => t.CategoriaId == categoriaId);

    public async Task<Categoria> AdicionarAsync(Categoria categoria)
    {
        _db.Categorias.Add(categoria);
        await _db.SaveChangesAsync();
        return categoria;
    }

    public async Task AtualizarAsync(Categoria categoria)
    {
        await _db.SaveChangesAsync();
    }

    public async Task RemoverAsync(Categoria categoria)
    {
        _db.Categorias.Remove(categoria);
        await _db.SaveChangesAsync();
    }
}
