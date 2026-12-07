using System.ComponentModel.DataAnnotations;

namespace VivaFit.API.Models;

public class Plano
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Nome { get; set; } = string.Empty;

    [MaxLength(300)]
    public string Descricao { get; set; } = string.Empty;

    [Range(0.01, 99999)]
    public decimal Valor { get; set; }

    [Range(1, 3650)]
    public int DuracaoDias { get; set; }

    public bool Ativo { get; set; } = true;

    public DateTime DataCadastro { get; set; }
        = DateTime.UtcNow;

    public ICollection<Matricula> Matriculas { get; set; }
        = new List<Matricula>();
}