using System.ComponentModel.DataAnnotations;

namespace VivaFit.API.Models;

public class Matricula
{
    public int Id { get; set; }

    [Required]
    public int AlunoId { get; set; }

    public Aluno Aluno { get; set; } = null!;

    [Required]
    public int PlanoId { get; set; }

    public Plano Plano { get; set; } = null!;

    public DateTime DataInicio { get; set; }

    public DateTime DataFim { get; set; }

    [MaxLength(20)]
    public string Status { get; set; } = "Ativa";

    public DateTime DataCadastro { get; set; }
        = DateTime.UtcNow;
}