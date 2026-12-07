using System.ComponentModel.DataAnnotations;

namespace VivaFit.API.Models;

public class Treino
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Nome { get; set; } = string.Empty;

    [MaxLength(500)]
    public string Descricao { get; set; } = string.Empty;

    [Required]
    public int AlunoId { get; set; }

    public Aluno Aluno { get; set; } = null!;

    [Required]
    public int ProfessorId { get; set; }

    public Professor Professor { get; set; } = null!;

    public DateTime DataCriacao { get; set; }
        = DateTime.UtcNow;

    public bool Ativo { get; set; } = true;
}