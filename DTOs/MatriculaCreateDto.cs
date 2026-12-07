using System.ComponentModel.DataAnnotations;

namespace VivaFit.API.DTOs;

public class MatriculaCreateDto
{
    [Range(1, int.MaxValue)]
    public int AlunoId { get; set; }

    [Range(1, int.MaxValue)]
    public int PlanoId { get; set; }

    public DateTime DataInicio { get; set; } = DateTime.UtcNow;
}
