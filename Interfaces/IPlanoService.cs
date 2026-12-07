using VivaFit.API.DTOs;

namespace VivaFit.API.Interfaces;

public interface IPlanoService
{
    Task<List<PlanoResponseDto>> ListarTodosAsync();
    Task<PlanoResponseDto?> BuscarPorIdAsync(int id);
    Task<PlanoResponseDto> CriarAsync(PlanoCreateDto dto);
    Task<PlanoResponseDto?> AtualizarAsync(int id, PlanoCreateDto dto);
    Task<bool> ExcluirAsync(int id);
}
