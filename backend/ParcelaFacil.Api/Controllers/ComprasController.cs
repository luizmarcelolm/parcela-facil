using Microsoft.AspNetCore.Mvc;
using ParcelaFacil.Api.DTOs;
using ParcelaFacil.Api.Services;

namespace ParcelaFacil.Api.Controllers;

[ApiController]
[Route("api/compras")]
public class ComprasController : ControllerBase
{
    private readonly CompraService _compraService;

    public ComprasController(CompraService compraService)
    {
        _compraService = compraService;
    }

    // GET /api/compras/simulacao?cursoId=1&parcelas=10 → parcelas sem salvar (usado no modal)
    [HttpGet("simulacao")]
    public async Task<IActionResult> Simular([FromQuery] int cursoId, [FromQuery] int parcelas)
    {
        try
        {
            var simulacao = await _compraService.SimularAsync(cursoId, parcelas);
            return Ok(simulacao);
        }
        catch (RegraDeNegocioException erro)
        {
            return BadRequest(new { mensagem = erro.Message });
        }
    }

    // POST /api/compras → cria aluno (se preciso) + compra + parcelas
    [HttpPost]
    public async Task<IActionResult> Criar([FromBody] CriarCompraDto dados)
    {
        try
        {
            var compra = await _compraService.CriarAsync(dados);
            // 201 Created: recurso novo criado. O corpo é a compra com as parcelas.
            return StatusCode(StatusCodes.Status201Created, compra);
        }
        catch (RegraDeNegocioException erro)
        {
            return BadRequest(new { mensagem = erro.Message });
        }
    }
}
