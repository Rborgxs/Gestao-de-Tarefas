using Sprint3.Models;
using Microsoft.EntityFrameworkCore;

namespace Sprint3.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Tarefa> Tarefas => Set<Tarefa>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Usuario>(e =>
        {
            e.ToTable("usuarios");
            e.HasKey(u => u.Id);
            e.Property(u => u.Nome).IsRequired().HasMaxLength(100);
            e.Property(u => u.Email).IsRequired().HasMaxLength(150);
            e.Property(u => u.Senha).IsRequired().HasMaxLength(100);
            e.Property(u => u.DataCriacao).HasColumnType("datetime(6)");
            e.HasIndex(u => u.Email).IsUnique();
        });

        modelBuilder.Entity<Categoria>(e =>
        {
            e.ToTable("categorias");
            e.HasKey(c => c.Id);
            e.Property(c => c.Nome).IsRequired().HasMaxLength(100);
            e.Property(c => c.Descricao).HasMaxLength(500);
            e.Property(c => c.Codigo).IsRequired().HasMaxLength(30);
            e.Property(c => c.Cor).IsRequired().HasMaxLength(7);
            e.Property(c => c.DataCriacao).HasColumnType("datetime(6)");
            e.HasIndex(c => c.Codigo).IsUnique();
        });

        modelBuilder.Entity<Tarefa>(e =>
        {
            e.ToTable("tarefas");
            e.HasKey(t => t.Id);
            e.Property(t => t.Titulo).IsRequired().HasMaxLength(150);
            e.Property(t => t.Descricao).HasMaxLength(2000);

            e.Property(t => t.Prioridade).HasConversion<string>().HasMaxLength(20).IsRequired();
            e.Property(t => t.Status).HasConversion<string>().HasMaxLength(20).IsRequired();

            e.Property(t => t.DataCriacao).HasColumnType("datetime(6)");
            e.Property(t => t.DataAtualizacao).HasColumnType("datetime(6)");
            e.Property(t => t.DataInicio).HasColumnType("datetime(6)");
            e.Property(t => t.DataVencimento).HasColumnType("datetime(6)");
            e.Property(t => t.DataConclusao).HasColumnType("datetime(6)");

            e.HasOne(t => t.Categoria)
             .WithMany(c => c.Tarefas)
             .HasForeignKey(t => t.CategoriaId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(t => t.Usuario)
             .WithMany(u => u.Tarefas)
             .HasForeignKey(t => t.UsuarioId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasIndex(t => t.UsuarioId);
            e.HasIndex(t => t.CategoriaId);
            e.HasIndex(t => t.Status);
            e.HasIndex(t => t.DataVencimento);
        });
    }
}
