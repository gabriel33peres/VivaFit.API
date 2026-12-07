using System.ComponentModel.DataAnnotations;

namespace VivaFit.API.Models;

public class Frequencia
{
    public int Id { get; set; }

    [Required]
    public int AlunoId { get; set; }

    public Aluno Aluno { get; set; } = null!;

    public DateTime DataEntrada { get; set; }
        = DateTime.UtcNow;

    public DateTime? DataSaida { get; set; }

    [MaxLength(300)]
    public string Observacao { get; set; } = string.Empty;
}