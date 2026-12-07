using System.ComponentModel.DataAnnotations;

namespace VivaFit.API.Models;

public class Avaliacao
{
    public int Id { get; set; }

    [Required]
    public int AlunoId { get; set; }

    public Aluno Aluno { get; set; } = null!;

    public decimal Peso { get; set; }

    public decimal Altura { get; set; }

    public decimal? PercentualGordura { get; set; }

    [MaxLength(500)]
    public string Observacoes { get; set; } = string.Empty;

    public DateTime DataAvaliacao { get; set; }
        = DateTime.UtcNow;
}