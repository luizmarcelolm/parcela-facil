using Microsoft.EntityFrameworkCore;
using ParcelaFacil.Api.Data;
using ParcelaFacil.Api.Models;

namespace ParcelaFacil.Api.Repositories;

// Acesso à tabela Alunos.
public class AlunoRepository
{
    private readonly AppDbContext _db;

    public AlunoRepository(AppDbContext db)
    {
        _db = db;
    }

    // Lista os alunos em ordem alfabética.
    // Se "busca" vier preenchida, filtra por nome, CPF, e-mail ou telefone
    // (contém o texto, sem diferenciar maiúsculas de minúsculas).
    public async Task<List<Aluno>> ListarAsync(string? busca)
    {
        var consulta = _db.Alunos.AsQueryable();

        if (!string.IsNullOrWhiteSpace(busca))
        {
            // ILIKE é o "LIKE sem diferenciar maiúsculas" do PostgreSQL. % = qualquer texto.
            var padrao = $"%{busca.Trim()}%";
            consulta = consulta.Where(a =>
                EF.Functions.ILike(a.Nome, padrao) ||
                EF.Functions.ILike(a.Cpf, padrao) ||
                EF.Functions.ILike(a.Email, padrao) ||
                EF.Functions.ILike(a.Telefone, padrao));
        }

        return await consulta
            .OrderBy(a => a.Nome)
            .ToListAsync();
    }

    // true se existe aluno com esse Id.
    public async Task<bool> ExisteAsync(int id)
    {
        return await _db.Alunos.AnyAsync(a => a.Id == id);
    }

    // Quantos alunos foram cadastrados dentro do intervalo [inicio, fim).
    public async Task<int> ContarCriadosNoPeriodoAsync(DateTime inicio, DateTime fim)
    {
        return await _db.Alunos.CountAsync(a => a.CriadoEm >= inicio && a.CriadoEm < fim);
    }

    // O aluno com esse CPF, ou null se não existir.
    public async Task<Aluno?> BuscarPorCpfAsync(string cpf)
    {
        return await _db.Alunos.FirstOrDefaultAsync(a => a.Cpf == cpf);
    }

    // Apaga o aluno junto com as compras e as parcelas dele.
    // Devolve false se o aluno não existir.
    public async Task<bool> ExcluirAsync(int id)
    {
        // Carrega compras e parcelas para o EF apagar tudo junto
        // (no Postgres a migration já tem "cascade", mas assim funciona em qualquer banco).
        var aluno = await _db.Alunos
            .Include(a => a.Compras)
            .ThenInclude(c => c.Parcelas)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (aluno == null)
        {
            return false;
        }

        _db.Alunos.Remove(aluno);
        await _db.SaveChangesAsync();
        return true;
    }
}
