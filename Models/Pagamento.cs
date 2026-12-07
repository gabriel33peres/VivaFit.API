using System.ComponentModel.DataAnnotations;

namespace VivaFit.API.Models;

public class Pagamento
{
    public int Id { get; set; }

    [Required]
    public int MatriculaId { get; set; }

    public Matricula Matricula { get; set; } = null!;

    [Required]
    [Range(0.01, 999999)]
    public decimal Valor { get; set; }

    public DateTime DataVencimento { get; set; }

    public DateTime? DataPagamento { get; set; }

    [Required]
    [MaxLength(30)]
    public string FormaPagamento { get; set; } = "Pix";

    [Required]
    [MaxLength(20)]
    public string Status { get; set; } = "Pendente";

    public DateTime DataCadastro { get; set; }
        = DateTime.UtcNow;
}