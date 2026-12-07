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
public class TreinosController(VivaFitDbContext db) : ControllerBase
{
    // GET: api/Treinos
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var treinos = await db.Treinos
            .Select(x => new
            {
                x.Id,
                x.Nome,
                x.Descricao,
                x.AlunoId,
                NomeAluno = x.Aluno.Nome,
                x.ProfessorId,
                NomeProfessor = x.Professor.Nome,
                x.DataCriacao,
                x.Ativo
            })
            .ToListAsync();

        return Ok(treinos);
    }

    // GET: api/Treinos/1
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var treino = await db.Treinos
            .Where(x => x.Id == id)
            .Select(x => new
            {
                x.Id,
                x.Nome,
                x.Descricao,
                x.AlunoId,
                NomeAluno = x.Aluno.Nome,
                x.ProfessorId,
                NomeProfessor = x.Professor.Nome,
                x.DataCriacao,
                x.Ativo
            })
            .FirstOrDefaultAsync();

        if (treino is null)
            return NotFound();

        return Ok(treino);
    }

    // POST: api/Treinos
    [HttpPost]
    public async Task<IActionResult> Post(TreinoCreateDto d)
    {
        var aluno = await db.Alunos.FindAsync(d.AlunoId);
        var professor = await db.Professores.FindAsync(d.ProfessorId);

        if (aluno is null || professor is null)
        {
            return BadRequest(new
            {
                mensagem = "Aluno ou professor não encontrado."
            });
        }

        if (!aluno.Ativo || !professor.Ativo)
        {
            return Conflict(new
            {
                mensagem = "Aluno e professor precisam estar ativos."
            });
        }

        var treino = new Treino
        {
            Nome = d.Nome,
            Descricao = d.Descricao,
            AlunoId = d.AlunoId,
            ProfessorId = d.ProfessorId
        };

        db.Treinos.Add(treino);
        await db.SaveChangesAsync();

        return CreatedAtAction(
            nameof(Get),
            new { id = treino.Id },
            new
            {
                treino.Id,
                treino.Nome,
                treino.Descricao,
                treino.AlunoId,
                NomeAluno = aluno.Nome,
                treino.ProfessorId,
                NomeProfessor = professor.Nome,
                treino.DataCriacao,
                treino.Ativo
            }
        );
    }

    // PUT: api/Treinos/1
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, TreinoCreateDto d)
    {
        var treino = await db.Treinos.FindAsync(id);

        if (treino is null)
            return NotFound();

        var aluno = await db.Alunos
            .FirstOrDefaultAsync(a => a.Id == d.AlunoId && a.Ativo);

        var professor = await db.Professores
            .FirstOrDefaultAsync(p => p.Id == d.ProfessorId && p.Ativo);

        if (aluno is null || professor is null)
        {
            return BadRequest(new
            {
                mensagem = "Aluno ou professor inexistente ou inativo."
            });
        }

        treino.Nome = d.Nome;
        treino.Descricao = d.Descricao;
        treino.AlunoId = d.AlunoId;
        treino.ProfessorId = d.ProfessorId;

        await db.SaveChangesAsync();

        return Ok(new
        {
            treino.Id,
            treino.Nome,
            treino.Descricao,
            treino.AlunoId,
            NomeAluno = aluno.Nome,
            treino.ProfessorId,
            NomeProfessor = professor.Nome,
            treino.DataCriacao,
            treino.Ativo
        });
    }

    // DELETE: api/Treinos/1
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var treino = await db.Treinos.FindAsync(id);

        if (treino is null)
            return NotFound();

        db.Treinos.Remove(treino);
        await db.SaveChangesAsync();

        return NoContent();
    }
}