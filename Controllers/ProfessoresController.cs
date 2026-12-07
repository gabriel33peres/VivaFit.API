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
public class ProfessoresController(VivaFitDbContext db) : ControllerBase
{
    // GET: api/Professores
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var professores = await db.Professores
            .Select(x => new
            {
                x.Id,
                x.Nome,
                x.Email,
                x.CPF,
                x.Telefone,
                x.Especialidade
            })
            .ToListAsync();

        return Ok(professores);
    }

    // GET: api/Professores/1
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var professor = await db.Professores
            .Where(x => x.Id == id)
            .Select(x => new
            {
                x.Id,
                x.Nome,
                x.Email,
                x.CPF,
                x.Telefone,
                x.Especialidade
            })
            .FirstOrDefaultAsync();

        if (professor is null)
            return NotFound();

        return Ok(professor);
    }

    // POST: api/Professores
    [HttpPost]
    public async Task<IActionResult> Post(ProfessorCreateDto d)
    {
        if (await db.Professores.AnyAsync(x =>
            x.CPF == d.CPF || x.Email == d.Email))
        {
            return Conflict(new
            {
                mensagem = "CPF ou e-mail já cadastrado."
            });
        }

        var professor = new Professor
        {
            Nome = d.Nome,
            Email = d.Email,
            CPF = d.CPF,
            Telefone = d.Telefone,
            Especialidade = d.Especialidade
        };

        db.Professores.Add(professor);
        await db.SaveChangesAsync();

        return CreatedAtAction(
            nameof(Get),
            new { id = professor.Id },
            new
            {
                professor.Id,
                professor.Nome,
                professor.Email,
                professor.CPF,
                professor.Telefone,
                professor.Especialidade
            }
        );
    }

    // PUT: api/Professores/1
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, ProfessorCreateDto d)
    {
        var professor = await db.Professores.FindAsync(id);

        if (professor is null)
            return NotFound();

        if (await db.Professores.AnyAsync(y =>
            y.Id != id &&
            (y.Email == d.Email || y.CPF == d.CPF)))
        {
            return Conflict(new
            {
                mensagem = "CPF ou e-mail já cadastrado."
            });
        }

        professor.Nome = d.Nome;
        professor.Email = d.Email;
        professor.CPF = d.CPF;
        professor.Telefone = d.Telefone;
        professor.Especialidade = d.Especialidade;

        await db.SaveChangesAsync();

        return Ok(new
        {
            professor.Id,
            professor.Nome,
            professor.Email,
            professor.CPF,
            professor.Telefone,
            professor.Especialidade
        });
    }

    // DELETE: api/Professores/1
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var professor = await db.Professores.FindAsync(id);

        if (professor is null)
            return NotFound();

        if (await db.Treinos.AnyAsync(t => t.ProfessorId == id))
        {
            return Conflict(new
            {
                mensagem = "Professor possui treinos vinculados."
            });
        }

        db.Professores.Remove(professor);

        await db.SaveChangesAsync();

        return NoContent();
    }
}