using Sprint3.Data;
using Sprint3.Repositories;
using Sprint3.Services;
using Sprint3.Models;
using Microsoft.EntityFrameworkCore;

namespace Sprint3.Repositories;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly AppDbContext _db;
    public UsuarioRepository(AppDbContext db) => _db = db;

    public Task<Usuario?> ObterPorIdAsync(int id) =>
        _db.Usuarios.FirstOrDefaultAsync(u => u.Id == id);

    public Task<Usuario?> ObterPorEmailAsync(string email) =>
        _db.Usuarios.FirstOrDefaultAsync(u => u.Email == email);

    public Task<bool> EmailExisteAsync(string email) =>
        _db.Usuarios.AnyAsync(u => u.Email == email);

    public async Task<Usuario> AdicionarAsync(Usuario usuario)
    {
        _db.Usuarios.Add(usuario);
        await _db.SaveChangesAsync();
        return usuario;
    }
}
