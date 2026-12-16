using Microsoft.EntityFrameworkCore;
using ParcelaFacil.Api.Models;

namespace ParcelaFacil.Api.Data;

// Representa o banco de dados. Cada DbSet é uma tabela.
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Curso> Cursos => Set<Curso>();
    public DbSet<Aluno> Alunos => Set<Aluno>();
    public DbSet<Compra> Compras => Set<Compra>();
    public DbSet<Parcela> Parcelas => Set<Parcela>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // CPF único: não pode haver dois alunos com o mesmo CPF.
        modelBuilder.Entity<Aluno>()
            .HasIndex(a => a.Cpf)
            .IsUnique();

        // Um aluno tem muitas compras; cada compra é de um aluno.
        modelBuilder.Entity<Compra>()
            .HasOne(c => c.Aluno)
            .WithMany(a => a.Compras)
            .HasForeignKey(c => c.AlunoId);

        // Um curso tem muitas compras; cada compra é de um curso.
        modelBuilder.Entity<Compra>()
            .HasOne(c => c.Curso)
            .WithMany(c => c.Compras)
            .HasForeignKey(c => c.CursoId);

        // Uma compra tem muitas parcelas; cada parcela é de uma compra.
        modelBuilder.Entity<Parcela>()
            .HasOne(p => p.Compra)
            .WithMany(c => c.Parcelas)
            .HasForeignKey(p => p.CompraId);
    }
}
