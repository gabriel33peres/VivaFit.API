using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VivaFit.API.DTOs;
using VivaFit.API.Interfaces;

namespace VivaFit.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class PlanosController : ControllerBase
{
    private readonly IPlanoService _service;

    public PlanosController(IPlanoService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<PlanoResponseDto>>> Listar()
    {
        return Ok(await _service.ListarTodosAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PlanoResponseDto>> BuscarPorId(int id)
    {
        var plano = await _service.BuscarPorIdAsync(id);

        if (plano is null)
        {
            return NotFound(new { mensagem = "Plano não encontrado." });
        }

        return Ok(plano);
    }

    [HttpPost]
    public async Task<ActionResult<PlanoResponseDto>> Criar(
        [FromBody] PlanoCreateDto dto)
    {
        try
        {
            var plano = await _service.CriarAsync(dto);
            return CreatedAtAction(nameof(BuscarPorId), new { id = plano.Id }, plano);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensagem = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<PlanoResponseDto>> Atualizar(
        int id,
        [FromBody] PlanoCreateDto dto)
    {
        try
        {
            var plano = await _service.AtualizarAsync(id, dto);

            if (plano is null)
            {
                return NotFound(new { mensagem = "Plano não encontrado." });
            }

            return Ok(plano);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensagem = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Excluir(int id)
    {
        try
        {
            var excluido = await _service.ExcluirAsync(id);

            return excluido
                ? NoContent()
                : NotFound(new { mensagem = "Plano não encontrado." });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensagem = ex.Message });
        }
    }
}
