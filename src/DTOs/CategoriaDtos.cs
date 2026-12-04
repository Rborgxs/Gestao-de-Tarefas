using System.ComponentModel.DataAnnotations;

namespace Sprint3.DTOs;

public class CategoriaCriarDto
{
    [Required(ErrorMessage = "O nome da categoria é obrigatório.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "O nome deve ter entre 2 e 100 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "A descrição deve ter no máximo 500 caracteres.")]
    public string? Descricao { get; set; }

    [Required(ErrorMessage = "O código da categoria é obrigatório.")]
    [StringLength(30, MinimumLength = 2, ErrorMessage = "O código deve ter entre 2 e 30 caracteres.")]
    [RegularExpression(@"^[A-Za-z0-9_-]+$", ErrorMessage = "O código aceita apenas letras, números, hífen e sublinhado.")]
    public string Codigo { get; set; } = string.Empty;

    [RegularExpression(@"^#[0-9A-Fa-f]{6}$", ErrorMessage = "A cor deve estar no formato hexadecimal #RRGGBB.")]
    public string? Cor { get; set; }
}

public class CategoriaAtualizarDto : CategoriaCriarDto { }

public class CategoriaAtivarDto
{
    [Required(ErrorMessage = "O campo 'ativo' é obrigatório.")]
    public bool? Ativo { get; set; }
}

public class CategoriaRespostaDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Cor { get; set; } = string.Empty;
    public bool Ativo { get; set; }
    public DateTime DataCriacao { get; set; }
}
