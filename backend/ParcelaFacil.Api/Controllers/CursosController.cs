using Microsoft.AspNetCore.Mvc;
using ParcelaFacil.Api.Services;

namespace ParcelaFacil.Api.Controllers;

[ApiController]
[Route("api/cursos")]
public class CursosController : ControllerBase
{
    private readonly CursoService _cursoService;

    public CursosController(CursoService cursoService)
    {
        _cursoService = cursoService;
    }

    // GET /api/cursos → lista os 6 cursos
    [HttpGet]
    public async Task<IActionResult> Listar()
    {
        var cursos = await _cursoService.ListarAsync();
        return Ok(cursos);
    }
}
