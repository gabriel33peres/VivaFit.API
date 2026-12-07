using System.ComponentModel.DataAnnotations;

namespace VivaFit.API.Models;

public class Professor
{
    public int Id { get; set; }

    [Required]
    [MaxLength(120)]
    public string Nome { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MaxLength(11)]
    public string CPF { get; set; } = string.Empty;

    [MaxLength(20)]
    public string Telefone { get; set; } = string.Empty;

    [MaxLength(100)]
    public string Especialidade { get; set; } = string.Empty;

    public bool Ativo { get; set; } = true;

    public DateTime DataContratacao { get; set; }
        = DateTime.UtcNow;

    public ICollection<Treino> Treinos { get; set; }
        = new List<Treino>();
}