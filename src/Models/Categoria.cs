namespace Sprint3.Models;

public class Categoria
{
    public int Id { get; set; }

    public string Nome { get; set; } = string.Empty;

    public string? Descricao { get; set; }

    public string Codigo { get; set; } = string.Empty;

    public string Cor { get; set; } = "#6c757d";

    public bool Ativo { get; set; } = true;

    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;

    public ICollection<Tarefa> Tarefas { get; set; } = new List<Tarefa>();
}
