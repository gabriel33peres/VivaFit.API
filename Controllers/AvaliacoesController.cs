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
public class AvaliacoesController(VivaFitDbContext db) : ControllerBase
{
    // GET: api/Avaliacoes
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var avaliacoes = await db.Avaliacoes
            .Select(x => new
            {
                x.Id,
                x.AlunoId,
                NomeAluno = x.Aluno.Nome,
                x.Peso,
                x.Altura,
                x.PercentualGordura,
                x.Observacoes,
                x.DataAvaliacao
            })
            .ToListAsync();

        return Ok(avaliacoes);
    }

    // GET: api/Avaliacoes/1
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var avaliacao = await db.Avaliacoes
            .Where(x => x.Id == id)
            .Select(x => new
            {
                x.Id,
                x.AlunoId,
                NomeAluno = x.Aluno.Nome,
                x.Peso,
                x.Altura,
                x.PercentualGordura,
                x.Observacoes,
                x.DataAvaliacao
            })
            .FirstOrDefaultAsync();

        if (avaliacao is null)
            return NotFound();

        return Ok(avaliacao);
    }

    // POST: api/Avaliacoes
    [HttpPost]
    public async Task<IActionResult> Post(AvaliacaoCreateDto d)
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

        var avaliacao = new Avaliacao
        {
            AlunoId = d.AlunoId,
            Peso = d.Peso,
            Altura = d.Altura,
            PercentualGordura = d.PercentualGordura,
            Observacoes = d.Observacoes
        };

        db.Avaliacoes.Add(avaliacao);
        await db.SaveChangesAsync();

        return CreatedAtAction(
            nameof(Get),
            new { id = avaliacao.Id },
            new
            {
                avaliacao.Id,
                avaliacao.AlunoId,
                NomeAluno = aluno.Nome,
                avaliacao.Peso,
                avaliacao.Altura,
                avaliacao.PercentualGordura,
                avaliacao.Observacoes,
                avaliacao.DataAvaliacao
            }
        );
    }

    // PUT: api/Avaliacoes/1
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, AvaliacaoCreateDto d)
    {
        var avaliacao = await db.Avaliacoes.FindAsync(id);

        if (avaliacao is null)
            return NotFound();

        var aluno = await db.Alunos
            .FirstOrDefaultAsync(a => a.Id == d.AlunoId && a.Ativo);

        if (aluno is null)
        {
            return BadRequest(new
            {
                mensagem = "Aluno não encontrado ou inativo."
            });
        }

        avaliacao.AlunoId = d.AlunoId;
        avaliacao.Peso = d.Peso;
        avaliacao.Altura = d.Altura;
        avaliacao.PercentualGordura = d.PercentualGordura;
        avaliacao.Observacoes = d.Observacoes;

        await db.SaveChangesAsync();

        return Ok(new
        {
            avaliacao.Id,
            avaliacao.AlunoId,
            NomeAluno = aluno.Nome,
            avaliacao.Peso,
            avaliacao.Altura,
            avaliacao.PercentualGordura,
            avaliacao.Observacoes,
            avaliacao.DataAvaliacao
        });
    }

    // DELETE: api/Avaliacoes/1
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var avaliacao = await db.Avaliacoes.FindAsync(id);

        if (avaliacao is null)
            return NotFound();

        db.Avaliacoes.Remove(avaliacao);

        await db.SaveChangesAsync();

        return NoContent();
    }
}