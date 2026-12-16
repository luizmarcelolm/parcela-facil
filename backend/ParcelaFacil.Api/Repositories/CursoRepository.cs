using Microsoft.EntityFrameworkCore;
using ParcelaFacil.Api.Data;
using ParcelaFacil.Api.Models;

namespace ParcelaFacil.Api.Repositories;

// Acesso à tabela Cursos.
public class CursoRepository
{
    private readonly AppDbContext _db;

    public CursoRepository(AppDbContext db)
    {
        _db = db;
    }

    // Todos os cursos, em ordem de cadastro.
    public async Task<List<Curso>> ListarAsync()
    {
        return await _db.Cursos
            .OrderBy(c => c.Id)
            .ToListAsync();
    }

    // Um curso pelo Id, ou null se não existir.
    public async Task<Curso?> BuscarPorIdAsync(int id)
    {
        return await _db.Cursos.FirstOrDefaultAsync(c => c.Id == id);
    }
}
