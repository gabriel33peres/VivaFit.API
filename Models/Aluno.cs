using System.ComponentModel.DataAnnotations;

namespace VivaFit.API.Models;

public class Aluno
{
    public int Id { get; set; }

    [Required]
    [MaxLength(120)]
    public string Nome { get; set; } = string.Empty;

    [Required]
    [MaxLength(11)]
    public string CPF { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [MaxLength(20)]
    public string Telefone { get; set; } = string.Empty;

    public DateTime DataNascimento { get; set; }

    public bool Ativo { get; set; } = true;

    public DateTime DataCadastro { get; set; } = DateTime.UtcNow;

    public ICollection<Matricula> Matriculas { get; set; }
        = new List<Matricula>();
    public ICollection<Avaliacao> Avaliacoes { get; set; } = new List<Avaliacao>();

    public ICollection<Frequencia> Frequencias { get; set; } = new List<Frequencia>();
}