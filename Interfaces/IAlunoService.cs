using VivaFit.API.DTOs;

namespace VivaFit.API.Interfaces;

public interface IAlunoService
{
    Task<List<AlunoResponseDto>> ListarTodosAsync();

    Task<AlunoResponseDto?> BuscarPorIdAsync(int id);

    Task<AlunoResponseDto> CriarAsync(AlunoCreateDto dto);

    Task<AlunoResponseDto?> AtualizarAsync(int id, AlunoUpdateDto dto);

    Task<bool> ExcluirAsync(int id);
}