using Microsoft.EntityFrameworkCore;
using ParcelaFacil.Api.Data;
using ParcelaFacil.Api.Models;

namespace ParcelaFacil.Api.Repositories;

// Acesso à tabela Compras.
public class CompraRepository
{
    private readonly AppDbContext _db;

    public CompraRepository(AppDbContext db)
    {
        _db = db;
    }

    // Compras de um aluno, da mais recente para a mais antiga,
    // já trazendo o curso e as parcelas (Include = JOIN no SQL).
    public async Task<List<Compra>> ListarPorAlunoAsync(int alunoId)
    {
        return await _db.Compras
            .Where(c => c.AlunoId == alunoId)
            .Include(c => c.Curso)
            .Include(c => c.Parcelas.OrderBy(p => p.Numero))
            .OrderByDescending(c => c.DataCompra)
            .ToListAsync();
    }

    // Compras com DataCompra dentro do intervalo [inicio, fim).
    public async Task<List<Compra>> ListarNoPeriodoAsync(DateTime inicio, DateTime fim)
    {
        return await _db.Compras
            .Where(c => c.DataCompra >= inicio && c.DataCompra < fim)
            .ToListAsync();
    }

    // Salva a compra. O EF também insere o que estiver ligado a ela e ainda não
    // existir no banco: as parcelas e, se for novo, o aluno.
    public async Task AdicionarAsync(Compra compra)
    {
        _db.Compras.Add(compra);
        await _db.SaveChangesAsync();
    }
}
