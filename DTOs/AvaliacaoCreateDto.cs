using System.ComponentModel.DataAnnotations;

namespace VivaFit.API.DTOs;

public class AvaliacaoCreateDto
{
    [Range(1, int.MaxValue)]
    public int AlunoId { get; set; }

    [Range(1, 500)]
    public decimal Peso { get; set; }

    [Range(0.5, 3)]
    public decimal Altura { get; set; }

    [Range(0, 100)]
    public decimal? PercentualGordura { get; set; }

    [MaxLength(500)]
    public string Observacoes { get; set; } = string.Empty;
}
