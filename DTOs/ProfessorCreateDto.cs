using System.ComponentModel.DataAnnotations;

namespace VivaFit.API.DTOs;

public class ProfessorCreateDto
{
    [Required, MaxLength(120)]
    public string Nome { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(11, MinimumLength = 11)]
    public string CPF { get; set; } = string.Empty;

    [MaxLength(20)]
    public string Telefone { get; set; } = string.Empty;

    [MaxLength(100)]
    public string Especialidade { get; set; } = string.Empty;
}
