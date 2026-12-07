using Microsoft.EntityFrameworkCore;
using VivaFit.API.Data;
using VivaFit.API.DTOs;
using VivaFit.API.Interfaces;
using VivaFit.API.Models;

namespace VivaFit.API.Services;

public class PlanoService : IPlanoService
{
    private readonly VivaFitDbContext _context;

    public PlanoService(VivaFitDbContext context)
    {
        _context = context;
    }

    public async Task<List<PlanoResponseDto>> ListarTodosAsync()
    {
        return await _context.Planos
            .AsNoTracking()
            .OrderBy(plano => plano.Nome)
            .Select(plano => new PlanoResponseDto
            {
                Id = plano.Id,
                Nome = plano.Nome,
                Descricao = plano.Descricao,
                Valor = plano.Valor,
                DuracaoDias = plano.DuracaoDias,
                Ativo = plano.Ativo,
                DataCadastro = plano.DataCadastro
            })
            .ToListAsync();
    }

    public async Task<PlanoResponseDto?> BuscarPorIdAsync(int id)
    {
        var plano = await _context.Planos
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == id);

        return plano is null ? null : Mapear(plano);
    }

    public async Task<PlanoResponseDto> CriarAsync(PlanoCreateDto dto)
    {
        var nome = dto.Nome.Trim();

        var existe = await _context.Planos
            .AnyAsync(plano => plano.Nome.ToLower() == nome.ToLower());

        if (existe)
        {
            throw new InvalidOperationException(
                "Já existe um plano com esse nome.");
        }

        var plano = new Plano
        {
            Nome = nome,
            Descricao = dto.Descricao.Trim(),
            Valor = dto.Valor,
            DuracaoDias = dto.DuracaoDias,
            Ativo = dto.Ativo,
            DataCadastro = DateTime.UtcNow
        };

        _context.Planos.Add(plano);
        await _context.SaveChangesAsync();

        return Mapear(plano);
    }

    public async Task<PlanoResponseDto?> AtualizarAsync(
        int id,
        PlanoCreateDto dto)
    {
        var plano = await _context.Planos.FindAsync(id);

        if (plano is null)
        {
            return null;
        }

        var nome = dto.Nome.Trim();
        var nomeExiste = await _context.Planos.AnyAsync(item =>
            item.Id != id && item.Nome.ToLower() == nome.ToLower());

        if (nomeExiste)
        {
            throw new InvalidOperationException(
                "Já existe outro plano com esse nome.");
        }

        plano.Nome = nome;
        plano.Descricao = dto.Descricao.Trim();
        plano.Valor = dto.Valor;
        plano.DuracaoDias = dto.DuracaoDias;
        plano.Ativo = dto.Ativo;

        await _context.SaveChangesAsync();

        return Mapear(plano);
    }

    public async Task<bool> ExcluirAsync(int id)
    {
        var plano = await _context.Planos.FindAsync(id);

        if (plano is null)
        {
            return false;
        }

        var possuiMatriculas = await _context.Matriculas
            .AnyAsync(matricula => matricula.PlanoId == id);

        if (possuiMatriculas)
        {
            throw new InvalidOperationException(
                "Não é possível excluir um plano que possui matrículas vinculadas.");
        }

        _context.Planos.Remove(plano);
        await _context.SaveChangesAsync();

        return true;
    }

    private static PlanoResponseDto Mapear(Plano plano)
    {
        return new PlanoResponseDto
        {
            Id = plano.Id,
            Nome = plano.Nome,
            Descricao = plano.Descricao,
            Valor = plano.Valor,
            DuracaoDias = plano.DuracaoDias,
            Ativo = plano.Ativo,
            DataCadastro = plano.DataCadastro
        };
    }
}
