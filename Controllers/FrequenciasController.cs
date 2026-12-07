using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VivaFit.API.Data;
using VivaFit.API.Models;
using VivaFit.API.DTOs;

namespace VivaFit.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class FrequenciasController(VivaFitDbContext db) : ControllerBase
{
    // GET: api/Frequencias
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var frequencias = await db.Frequencias
            .Select(x => new
            {
                x.Id,
                x.AlunoId,
                NomeAluno = x.Aluno.Nome,
                x.DataEntrada,
                x.DataSaida,
                x.Observacao
            })
            .ToListAsync();

        return Ok(frequencias);
    }

    // GET: api/Frequencias/1
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var frequencia = await db.Frequencias
            .Where(x => x.Id == id)
            .Select(x => new
            {
                x.Id,
                x.AlunoId,
                NomeAluno = x.Aluno.Nome,
                x.DataEntrada,
                x.DataSaida,
                x.Observacao
            })
            .FirstOrDefaultAsync();

        if (frequencia is null)
            return NotFound();

        return Ok(frequencia);
    }

    // POST: api/Frequencias
    [HttpPost]
    public async Task<IActionResult> Post(FrequenciaCreateDto d)
    {
        var aluno = await db.Alunos
            .FirstOrDefaultAsync(a => a.Id == d.AlunoId && a.Ativo);

        if (aluno is null)
        {
            return BadRequest(new
            {
                mensagem = "Aluno não encontrado ou inativo."
            });
        }

        var frequencia = new Frequencia
        {
            AlunoId = d.AlunoId,
            Observacao = d.Observacao,
            DataEntrada = DateTime.UtcNow
        };

        db.Frequencias.Add(frequencia);
        await db.SaveChangesAsync();

        return CreatedAtAction(
            nameof(Get),
            new { id = frequencia.Id },
            new
            {
                frequencia.Id,
                frequencia.AlunoId,
                NomeAluno = aluno.Nome,
                frequencia.DataEntrada,
                frequencia.DataSaida,
                frequencia.Observacao
            }
        );
    }

    // PUT: api/Frequencias/1/saida
    [HttpPut("{id:int}/saida")]
    public async Task<IActionResult> Saida(int id)
    {
        var frequencia = await db.Frequencias.FindAsync(id);

        if (frequencia is null)
            return NotFound();

        if (frequencia.DataSaida != null)
        {
            return Conflict(new
            {
                mensagem = "Saída já registrada."
            });
        }

        frequencia.DataSaida = DateTime.UtcNow;

        await db.SaveChangesAsync();

        return Ok(new
        {
            frequencia.Id,
            frequencia.AlunoId,
            frequencia.DataEntrada,
            frequencia.DataSaida,
            frequencia.Observacao
        });
    }

    // DELETE: api/Frequencias/1
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var frequencia = await db.Frequencias.FindAsync(id);

        if (frequencia is null)
            return NotFound();

        db.Frequencias.Remove(frequencia);

        await db.SaveChangesAsync();

        return NoContent();
    }
}