namespace VivaFit.API.DTOs;

public class PlanoResponseDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public decimal Valor { get; set; }
    public int DuracaoDias { get; set; }
    public bool Ativo { get; set; }
    public DateTime DataCadastro { get; set; }
}
