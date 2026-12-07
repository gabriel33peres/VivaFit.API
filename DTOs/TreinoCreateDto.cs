using System.ComponentModel.DataAnnotations;

namespace VivaFit.API.DTOs;

public class TreinoCreateDto
{
    [Required, MaxLength(100)]
    public string Nome { get; set; } = string.Empty;

    [MaxLength(500)]
    public string Descricao { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int AlunoId { get; set; }

    [Range(1, int.MaxValue)]
    public int ProfessorId { get; set; }
}
