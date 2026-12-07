using System.ComponentModel.DataAnnotations;

namespace VivaFit.API.DTOs;

public class AlunoUpdateDto
{
    [Required]
    [MaxLength(120)]
    public string Nome { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [MaxLength(20)]
    public string Telefone { get; set; } = string.Empty;

    public DateTime DataNascimento { get; set; }

    public bool Ativo { get; set; }
}