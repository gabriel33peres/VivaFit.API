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
public class MatriculasController(VivaFitDbContext db) : ControllerBase
{
    // GET: api/Matriculas
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var matriculas = await db.Matriculas
            .Include(x => x.Aluno)
            .Include(x => x.Plano)
            .Select(x => new
            {
                x.Id,
                x.AlunoId,
                NomeAluno = x.Aluno.Nome,
                x.PlanoId,
                NomePlano = x.Plano.Nome,
                ValorPlano = x.Plano.Valor,
                x.DataInicio,
                x.DataFim,
                x.Status,
                x.DataCadastro
            })
            .ToListAsync();

        return Ok(matriculas);
    }

    // GET: api/Matriculas/1
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var matricula = await db.Matriculas
            .Where(x => x.Id == id)
            .Select(x => new
            {
                x.Id,
                x.AlunoId,
                NomeAluno = x.Aluno.Nome,
                x.PlanoId,
                NomePlano = x.Plano.Nome,
                ValorPlano = x.Plano.Valor,
                x.DataInicio,
                x.DataFim,
                x.Status
            })
            .FirstOrDefaultAsync();

        if (matricula is null)
            return NotFound();

        return Ok(matricula);
    }

    // POST: api/Matriculas
    [HttpPost]
    public async Task<IActionResult> Post(MatriculaCreateDto d)
    {
        var aluno = await db.Alunos.FindAsync(d.AlunoId);
        var plano = await db.Planos.FindAsync(d.PlanoId);

        if (aluno is null || plano is null)
            return BadRequest(new
            {
                mensagem = "Aluno ou plano não encontrado."
            });

        if (!aluno.Ativo || !plano.Ativo)
            return Conflict(new
            {
                mensagem = "Aluno e plano precisam estar ativos."
            });

        if (await db.Matriculas.AnyAsync(m =>
            m.AlunoId == d.AlunoId &&
            m.Status == "Ativa" &&
            m.DataFim >= DateTime.UtcNow))
        {
            return Conflict(new
            {
                mensagem = "Aluno já possui matrícula ativa."
            });
        }

        var inicio = d.DataInicio == default
            ? DateTime.UtcNow
            : d.DataInicio;

        var matricula = new Matricula
        {
            AlunoId = d.AlunoId,
            PlanoId = d.PlanoId,
            DataInicio = inicio,
            DataFim = inicio.AddDays(plano.DuracaoDias),
            Status = "Ativa"
        };

        db.Matriculas.Add(matricula);
        await db.SaveChangesAsync();

        return CreatedAtAction(
            nameof(Get),
            new { id = matricula.Id },
            new
            {
                matricula.Id,
                matricula.AlunoId,
                NomeAluno = aluno.Nome,
                matricula.PlanoId,
                NomePlano = plano.Nome,
                ValorPlano = plano.Valor,
                matricula.DataInicio,
                matricula.DataFim,
                matricula.Status
            }
        );
    }

    // PUT: api/Matriculas/1/cancelar
    [HttpPut("{id:int}/cancelar")]
    public async Task<IActionResult> Cancelar(int id)
    {
        var matricula = await db.Matriculas.FindAsync(id);

        if (matricula is null)
            return NotFound();

        matricula.Status = "Cancelada";

        await db.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/Matriculas/1
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var matricula = await db.Matriculas.FindAsync(id);

        if (matricula is null)
            return NotFound();

        if (await db.Pagamentos.AnyAsync(p =>
            p.MatriculaId == id))
        {
            return Conflict(new
            {
                mensagem = "Não é possível excluir matrícula com pagamentos."
            });
        }

        db.Matriculas.Remove(matricula);

        await db.SaveChangesAsync();

        return NoContent();
    }
}