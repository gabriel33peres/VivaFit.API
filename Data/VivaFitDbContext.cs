using Microsoft.EntityFrameworkCore;
using VivaFit.API.Models;

namespace VivaFit.API.Data;

public class VivaFitDbContext : DbContext
{
    public VivaFitDbContext(
        DbContextOptions<VivaFitDbContext> options)
        : base(options)
    {
    }

    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Aluno> Alunos => Set<Aluno>();
    public DbSet<Professor> Professores => Set<Professor>();
    public DbSet<Plano> Planos => Set<Plano>();
    public DbSet<Matricula> Matriculas => Set<Matricula>();
    public DbSet<Treino> Treinos => Set<Treino>();
    public DbSet<Pagamento> Pagamentos => Set<Pagamento>();
    public DbSet<Avaliacao> Avaliacoes => Set<Avaliacao>();
    public DbSet<Frequencia> Frequencias => Set<Frequencia>();

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Aluno
        modelBuilder.Entity<Aluno>()
            .HasIndex(a => a.CPF)
            .IsUnique();

        modelBuilder.Entity<Aluno>()
            .HasIndex(a => a.Email)
            .IsUnique();

        // Matrícula: Aluno e Plano
        modelBuilder.Entity<Matricula>()
            .HasOne(m => m.Aluno)
            .WithMany(a => a.Matriculas)
            .HasForeignKey(m => m.AlunoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Matricula>()
            .HasOne(m => m.Plano)
            .WithMany(p => p.Matriculas)
            .HasForeignKey(m => m.PlanoId)
            .OnDelete(DeleteBehavior.Restrict);

        // Treino: Aluno e Professor
        modelBuilder.Entity<Treino>()
            .HasOne(t => t.Aluno)
            .WithMany()
            .HasForeignKey(t => t.AlunoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Treino>()
            .HasOne(t => t.Professor)
            .WithMany(p => p.Treinos)
            .HasForeignKey(t => t.ProfessorId)
            .OnDelete(DeleteBehavior.Restrict);

        // Pagamento
        modelBuilder.Entity<Pagamento>()
            .HasOne(p => p.Matricula)
            .WithMany()
            .HasForeignKey(p => p.MatriculaId)
            .OnDelete(DeleteBehavior.Restrict);

        // Avaliação
        modelBuilder.Entity<Avaliacao>()
            .HasOne(a => a.Aluno)
            .WithMany(a => a.Avaliacoes)
            .HasForeignKey(a => a.AlunoId)
            .OnDelete(DeleteBehavior.Restrict);

        // Frequência
        modelBuilder.Entity<Frequencia>()
            .HasOne(f => f.Aluno)
            .WithMany(a => a.Frequencias)
            .HasForeignKey(f => f.AlunoId)
            .OnDelete(DeleteBehavior.Restrict);

        // Precisão dos valores monetários
        modelBuilder.Entity<Plano>()
            .Property(p => p.Valor)
            .HasPrecision(10, 2);

        modelBuilder.Entity<Pagamento>()
            .Property(p => p.Valor)
            .HasPrecision(10, 2);

        modelBuilder.Entity<Avaliacao>()
            .Property(a => a.Peso).HasPrecision(6, 2);

        modelBuilder.Entity<Avaliacao>()
            .Property(a => a.Altura).HasPrecision(4, 2);

        modelBuilder.Entity<Avaliacao>()
            .Property(a => a.PercentualGordura).HasPrecision(5, 2);
    }
}