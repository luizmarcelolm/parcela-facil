using Microsoft.EntityFrameworkCore;
using ParcelaFacil.Api.Data;
using ParcelaFacil.Api.Models;

namespace ParcelaFacil.Api.Repositories;

// Acesso à tabela Parcelas.
public class ParcelaRepository
{
    private readonly AppDbContext _db;

    public ParcelaRepository(AppDbContext db)
    {
        _db = db;
    }

    // Uma parcela pelo Id, ou null se não existir.
    public async Task<Parcela?> BuscarPorIdAsync(int id)
    {
        return await _db.Parcelas.FirstOrDefaultAsync(p => p.Id == id);
    }

    // Grava no banco as alterações feitas nas entidades carregadas (ex.: parcela paga).
    public async Task SalvarAsync()
    {
        await _db.SaveChangesAsync();
    }

    // Parcelas pagas com DataPagamento dentro do intervalo [inicio, fim).
    public async Task<List<Parcela>> ListarPagasNoPeriodoAsync(DateTime inicio, DateTime fim)
    {
        return await _db.Parcelas
            .Where(p => p.Status == StatusParcela.Paga
                && p.DataPagamento >= inicio
                && p.DataPagamento < fim)
            .ToListAsync();
    }

    // Todas as parcelas ainda não pagas (no prazo e atrasadas).
    public async Task<List<Parcela>> ListarPendentesAsync()
    {
        return await _db.Parcelas
            .Where(p => p.Status == StatusParcela.Pendente)
            .ToListAsync();
    }

    // Parcelas com vencimento entre as datas (inclusive as duas).
    public async Task<List<Parcela>> ListarPorVencimentoAsync(DateOnly inicio, DateOnly fim)
    {
        return await _db.Parcelas
            .Where(p => p.Vencimento >= inicio && p.Vencimento <= fim)
            .ToListAsync();
    }
}
