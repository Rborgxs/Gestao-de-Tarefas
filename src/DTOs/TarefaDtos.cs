using System.ComponentModel.DataAnnotations;
using Sprint3.Models;

namespace Sprint3.DTOs;

public class TarefaCriarDto : IValidatableObject
{
    [Required(ErrorMessage = "O título é obrigatório.")]
    [StringLength(150, MinimumLength = 3, ErrorMessage = "O título deve ter entre 3 e 150 caracteres.")]
    public string Titulo { get; set; } = string.Empty;

    [StringLength(2000, ErrorMessage = "A descrição deve ter no máximo 2000 caracteres.")]
    public string? Descricao { get; set; }

    [Required(ErrorMessage = "A prioridade é obrigatória (Baixa, Media, Alta ou Urgente).")]
    [EnumDataType(typeof(PrioridadeTarefa), ErrorMessage = "Prioridade inválida.")]
    public PrioridadeTarefa? Prioridade { get; set; }

    public DateTime? DataInicio { get; set; }

    public DateTime? DataVencimento { get; set; }

    [Required(ErrorMessage = "A categoria é obrigatória.")]
    [Range(1, int.MaxValue, ErrorMessage = "Categoria inválida.")]
    public int? CategoriaId { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext contexto)
    {
        if (DataInicio.HasValue && DataVencimento.HasValue && DataVencimento < DataInicio)
            yield return new ValidationResult(
                "A data de vencimento não pode ser anterior à data de início.",
                new[] { nameof(DataVencimento) });

        if (!string.IsNullOrWhiteSpace(Titulo) && Titulo.Trim().Length < 3)
            yield return new ValidationResult("O título não pode ser vazio ou só espaços.", new[] { nameof(Titulo) });
    }
}

public class TarefaAtualizarDto : TarefaCriarDto
{
    [Required(ErrorMessage = "O status é obrigatório (Pendente, EmAndamento, Concluida ou Cancelada).")]
    [EnumDataType(typeof(StatusTarefa), ErrorMessage = "Status inválido.")]
    public StatusTarefa? Status { get; set; }
}

public class TarefaStatusDto
{
    [Required(ErrorMessage = "O status é obrigatório (Pendente, EmAndamento, Concluida ou Cancelada).")]
    [EnumDataType(typeof(StatusTarefa), ErrorMessage = "Status inválido.")]
    public StatusTarefa? Status { get; set; }
}

public class TarefaPrioridadeDto
{
    [Required(ErrorMessage = "A prioridade é obrigatória (Baixa, Media, Alta ou Urgente).")]
    [EnumDataType(typeof(PrioridadeTarefa), ErrorMessage = "Prioridade inválida.")]
    public PrioridadeTarefa? Prioridade { get; set; }
}

public class TarefaRespostaDto
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public PrioridadeTarefa Prioridade { get; set; }
    public StatusTarefa Status { get; set; }
    public DateTime DataCriacao { get; set; }
    public DateTime DataAtualizacao { get; set; }
    public DateTime? DataInicio { get; set; }
    public DateTime? DataVencimento { get; set; }
    public DateTime? DataConclusao { get; set; }
    public int CategoriaId { get; set; }
    public string? CategoriaNome { get; set; }
    public string? CategoriaCor { get; set; }
    public int UsuarioId { get; set; }

    public bool Atrasada { get; set; }
}

public class TarefaFiltroDto
{
    public string? Titulo { get; set; }

    public string? Descricao { get; set; }

    public int? CategoriaId { get; set; }

    [EnumDataType(typeof(PrioridadeTarefa), ErrorMessage = "Prioridade inválida.")]
    public PrioridadeTarefa? Prioridade { get; set; }

    [EnumDataType(typeof(StatusTarefa), ErrorMessage = "Status inválido.")]
    public StatusTarefa? Status { get; set; }

    public DateTime? CriadaDe { get; set; }

    public DateTime? CriadaAte { get; set; }

    public DateTime? VenceDe { get; set; }

    public DateTime? VenceAte { get; set; }

    public bool? Atrasadas { get; set; }

    public bool? VencimentoProximo { get; set; }

    [Range(1, 365, ErrorMessage = "diasVencimentoProximo deve estar entre 1 e 365.")]
    public int DiasVencimentoProximo { get; set; } = 7;
}

public class TarefaResumoDto
{
    public int Total { get; set; }
    public int Pendentes { get; set; }
    public int EmAndamento { get; set; }
    public int Concluidas { get; set; }
    public int Canceladas { get; set; }
    public int Atrasadas { get; set; }
    public int VencimentoProximo { get; set; }
}
