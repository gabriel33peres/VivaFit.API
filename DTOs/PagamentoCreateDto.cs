using System.ComponentModel.DataAnnotations;

namespace VivaFit.API.DTOs;

public class PagamentoCreateDto
{
    [Range(1, int.MaxValue)]
    public int MatriculaId { get; set; }

    [Range(0.01, 999999)]
    public decimal Valor { get; set; }

    public DateTime DataVencimento { get; set; }

    [Required, MaxLength(30)]
    public string FormaPagamento { get; set; } = "Pix";
}
