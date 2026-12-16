using ParcelaFacil.Api.DTOs;
using ParcelaFacil.Api.Repositories;

namespace ParcelaFacil.Api.Services;

// Regras ligadas a cursos.
public class CursoService
{
    private readonly CursoRepository _cursoRepository;

    public CursoService(CursoRepository cursoRepository)
    {
        _cursoRepository = cursoRepository;
    }

    // Lista os cursos já no formato de saída da API.
    public async Task<List<CursoDto>> ListarAsync()
    {
        var cursos = await _cursoRepository.ListarAsync();

        return cursos
            .Select(c => new CursoDto(c.Id, c.Nome, c.Descricao, c.ImagemUrl, c.PrecoCentavos))
            .ToList();
    }
}
