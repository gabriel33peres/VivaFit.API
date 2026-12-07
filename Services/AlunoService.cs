using Microsoft.EntityFrameworkCore;
using VivaFit.API.Data;
using VivaFit.API.DTOs;
using VivaFit.API.Interfaces;
using VivaFit.API.Models;

namespace VivaFit.API.Services;

public class AlunoService : IAlunoService
{
    private readonly VivaFitDbContext _context;

    public AlunoService(VivaFitDbContext context)
    {
        _context = context;
    }

    public async Task<List<AlunoResponseDto>> ListarTodosAsync()
    {
        return await _context.Alunos
            .Select(a => new AlunoResponseDto
            {
                Id = a.Id,
                Nome = a.Nome,
                CPF = a.CPF,
                Email = a.Email,
                Telefone = a.Telefone,
                DataNascimento = a.DataNascimento,
                Ativo = a.Ativo,
                DataCadastro = a.DataCadastro
            })
            .ToListAsync();
    }

    public async Task<AlunoResponseDto?> BuscarPorIdAsync(int id)
    {
        var aluno = await _context.Alunos.FindAsync(id);

        if (aluno == null)
            return null;

        return MapearAluno(aluno);
    }

    public async Task<AlunoResponseDto> CriarAsync(AlunoCreateDto dto)
    {
        bool existe = await _context.Alunos.AnyAsync(a =>
            a.CPF == dto.CPF || a.Email == dto.Email);

        if (existe)
            throw new InvalidOperationException(
                "Já existe um aluno com esse CPF ou e-mail.");

        var aluno = new Aluno
        {
            Nome = dto.Nome,
            CPF = dto.CPF,
            Email = dto.Email,
            Telefone = dto.Telefone,
            DataNascimento = dto.DataNascimento,
            Ativo = true,
            DataCadastro = DateTime.UtcNow
        };

        _context.Alunos.Add(aluno);
        await _context.SaveChangesAsync();

        return MapearAluno(aluno);
    }

    public async Task<AlunoResponseDto?> AtualizarAsync(
        int id, AlunoUpdateDto dto)
    {
        var aluno = await _context.Alunos.FindAsync(id);

        if (aluno == null)
            return null;

        bool emailExiste = await _context.Alunos.AnyAsync(a =>
            a.Email == dto.Email && a.Id != id);

        if (emailExiste)
            throw new InvalidOperationException(
                "Esse e-mail já está cadastrado.");

        aluno.Nome = dto.Nome;
        aluno.Email = dto.Email;
        aluno.Telefone = dto.Telefone;
        aluno.DataNascimento = dto.DataNascimento;
        aluno.Ativo = dto.Ativo;

        await _context.SaveChangesAsync();

        return MapearAluno(aluno);
    }

    public async Task<bool> ExcluirAsync(int id)
    {
        var aluno = await _context.Alunos.FindAsync(id);

        if (aluno == null)
            return false;

        var possuiVinculos =
            await _context.Matriculas.AnyAsync(item => item.AlunoId == id) ||
            await _context.Treinos.AnyAsync(item => item.AlunoId == id) ||
            await _context.Avaliacoes.AnyAsync(item => item.AlunoId == id) ||
            await _context.Frequencias.AnyAsync(item => item.AlunoId == id);

        if (possuiVinculos)
        {
            throw new InvalidOperationException(
                "Não é possível excluir um aluno que possui matrículas, treinos, avaliações ou frequências vinculadas. Inative o cadastro.");
        }

        _context.Alunos.Remove(aluno);
        await _context.SaveChangesAsync();

        return true;
    }

    private static AlunoResponseDto MapearAluno(Aluno aluno)
    {
        return new AlunoResponseDto
        {
            Id = aluno.Id,
            Nome = aluno.Nome,
            CPF = aluno.CPF,
            Email = aluno.Email,
            Telefone = aluno.Telefone,
            DataNascimento = aluno.DataNascimento,
            Ativo = aluno.Ativo,
            DataCadastro = aluno.DataCadastro
        };
    }
}