using System.ComponentModel.DataAnnotations;

namespace VivaFit.API.DTOs;

public class PlanoCreateDto
{
    [Required, MaxLength(100)]
    public string Nome { get; set; } = string.Empty;

    [MaxLength(300)]
    public string Descricao { get; set; } = string.Empty;

    [Range(0.01, 99999)]
    public decimal Valor { get; set; }

    [Range(1, 3650)]
    public int DuracaoDias { get; set; }

    public bool Ativo { get; set; } = true;
}
