using Microsoft.AspNetCore.Mvc;
using ParcelaFacil.Api.Services;

namespace ParcelaFacil.Api.Controllers;

[ApiController]
[Route("api/alunos")]
public class AlunosController : ControllerBase
{
    private readonly AlunoService _alunoService;
    private readonly IWebHostEnvironment _ambiente;

    public AlunosController(AlunoService alunoService, IWebHostEnvironment ambiente)
    {
        _alunoService = alunoService;
        _ambiente = ambiente;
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

    // DELETE /api/alunos/5 → apaga o aluno com as compras e parcelas dele.
    // Existe para o teste ponta a ponta limpar o que criou no banco.
    // Só funciona no ambiente de desenvolvimento (dotnet run): em produção
    // (Render) responde 404, porque a API não tem login e qualquer um poderia apagar dados.
    [HttpDelete("{id}")]
    public async Task<IActionResult> Excluir(int id)
    {
        if (!_ambiente.IsDevelopment())
        {
            return NotFound();
        }

        var excluiu = await _alunoService.ExcluirAsync(id);

        if (!excluiu)
        {
            return NotFound(new { mensagem = "Aluno não encontrado." });
        }

        return NoContent();
    }
}
