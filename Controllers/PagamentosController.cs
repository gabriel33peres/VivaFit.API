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
public class PagamentosController(VivaFitDbContext db) : ControllerBase
{
    // GET: api/Pagamentos
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var pagamentos = await db.Pagamentos
            .Select(x => new
            {
                x.Id,
                x.MatriculaId,
                x.Valor,
                x.DataVencimento,
                x.DataPagamento,
                x.FormaPagamento,
                x.Status
            })
            .ToListAsync();

        return Ok(pagamentos);
    }

    // GET: api/Pagamentos/1
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var pagamento = await db.Pagamentos
            .Where(x => x.Id == id)
            .Select(x => new
            {
                x.Id,
                x.MatriculaId,
                x.Valor,
                x.DataVencimento,
                x.DataPagamento,
                x.FormaPagamento,
                x.Status
            })
            .FirstOrDefaultAsync();

        if (pagamento is null)
            return NotFound();

        return Ok(pagamento);
    }

    // POST: api/Pagamentos
    [HttpPost]
    public async Task<IActionResult> Post(PagamentoCreateDto d)
    {
        if (!await db.Matriculas.AnyAsync(m => m.Id == d.MatriculaId))
        {
            return BadRequest(new
            {
                mensagem = "Matrícula não encontrada."
            });
        }

        var pagamento = new Pagamento
        {
            MatriculaId = d.MatriculaId,
            Valor = d.Valor,
            DataVencimento = d.DataVencimento,
            FormaPagamento = d.FormaPagamento,
            Status = "Pendente"
        };

        db.Pagamentos.Add(pagamento);
        await db.SaveChangesAsync();

        return CreatedAtAction(
            nameof(Get),
            new { id = pagamento.Id },
            new
            {
                pagamento.Id,
                pagamento.MatriculaId,
                pagamento.Valor,
                pagamento.DataVencimento,
                pagamento.DataPagamento,
                pagamento.FormaPagamento,
                pagamento.Status
            }
        );
    }

    // PUT: api/Pagamentos/1/pagar
    [HttpPut("{id:int}/pagar")]
    public async Task<IActionResult> Pagar(int id)
    {
        var pagamento = await db.Pagamentos.FindAsync(id);

        if (pagamento is null)
            return NotFound();

        if (pagamento.Status == "Pago")
        {
            return Conflict(new
            {
                mensagem = "Pagamento já quitado."
            });
        }

        pagamento.Status = "Pago";
        pagamento.DataPagamento = DateTime.UtcNow;

        await db.SaveChangesAsync();

        return Ok(new
        {
            pagamento.Id,
            pagamento.MatriculaId,
            pagamento.Valor,
            pagamento.DataVencimento,
            pagamento.DataPagamento,
            pagamento.FormaPagamento,
            pagamento.Status
        });
    }

    // DELETE: api/Pagamentos/1
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var pagamento = await db.Pagamentos.FindAsync(id);

        if (pagamento is null)
            return NotFound();

        db.Pagamentos.Remove(pagamento);

        await db.SaveChangesAsync();

        return NoContent();
    }
}