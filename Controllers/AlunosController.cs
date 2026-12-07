using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VivaFit.API.DTOs;
using VivaFit.API.Interfaces;

namespace VivaFit.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class AlunosController : ControllerBase
{
    private readonly IAlunoService _service;

    public AlunosController(IAlunoService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> Listar()
    {
        return Ok(await _service.ListarTodosAsync());
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> BuscarPorId(int id)
    {
        var aluno = await _service.BuscarPorIdAsync(id);

        if (aluno == null)
            return NotFound(new
            {
                mensagem = "Aluno não encontrado."
            });

        return Ok(aluno);
    }

    [HttpPost]
    public async Task<IActionResult> Criar(AlunoCreateDto dto)
    {
        try
        {
            var aluno = await _service.CriarAsync(dto);

            return CreatedAtAction(
                nameof(BuscarPorId),
                new { id = aluno.Id },
                aluno
            );
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new
            {
                mensagem = ex.Message
            });
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Atualizar(
        int id,
        AlunoUpdateDto dto)
    {
        try
        {
            var aluno = await _service.AtualizarAsync(id, dto);

            if (aluno == null)
                return NotFound(new
                {
                    mensagem = "Aluno não encontrado."
                });

            return Ok(aluno);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new
            {
                mensagem = ex.Message
            });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Excluir(int id)
    {
        try
        {
            var excluido = await _service.ExcluirAsync(id);

            if (!excluido)
            {
                return NotFound(new { mensagem = "Aluno não encontrado." });
            }

            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensagem = ex.Message });
        }
    }
}