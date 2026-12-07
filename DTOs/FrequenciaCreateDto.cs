using System.ComponentModel.DataAnnotations;

namespace VivaFit.API.DTOs;

public class FrequenciaCreateDto
{
    [Range(1, int.MaxValue)]
    public int AlunoId { get; set; }

    [MaxLength(300)]
    public string Observacao { get; set; } = string.Empty;
}
