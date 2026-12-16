using Microsoft.AspNetCore.Mvc;
using ParcelaFacil.Api.Services;

namespace ParcelaFacil.Api.Controllers;

[ApiController]
[Route("api/alunos")]
public class AlunosController : ControllerBase
{
    private readonly AlunoService _alunoService;

    public AlunosController(AlunoService alunoService)
    {
        _alunoService = alunoService;
    }

    // GET /api/alunos?busca=ana → lista alunos (busca por nome, CPF, e-mail ou telefone)
    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] string? busca)
    {
        var alunos = await _alunoService.ListarAsync(busca);
        return Ok(alunos);
    }

    // GET /api/alunos/5/compras → compras do aluno com as parcelas
    [HttpGet("{id}/compras")]
    public async Task<IActionResult> ListarCompras(int id)
    {
        var compras = await _alunoService.ListarComprasAsync(id);

        if (compras == null)
        {
            return NotFound(new { mensagem = "Aluno não encontrado." });
        }

        return Ok(compras);
    }
}
