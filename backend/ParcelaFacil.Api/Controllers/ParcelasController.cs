using Microsoft.AspNetCore.Mvc;
using ParcelaFacil.Api.Services;

namespace ParcelaFacil.Api.Controllers;

[ApiController]
[Route("api/parcelas")]
public class ParcelasController : ControllerBase
{
    private readonly ParcelaService _parcelaService;

    public ParcelasController(ParcelaService parcelaService)
    {
        _parcelaService = parcelaService;
    }

    // PATCH /api/parcelas/5/pagar → marca a parcela como paga
    [HttpPatch("{id}/pagar")]
    public async Task<IActionResult> Pagar(int id)
    {
        try
        {
            var parcela = await _parcelaService.PagarAsync(id);

            if (parcela == null)
            {
                return NotFound(new { mensagem = "Parcela não encontrada." });
            }

            return Ok(parcela);
        }
        catch (RegraDeNegocioException erro)
        {
            return BadRequest(new { mensagem = erro.Message });
        }
    }
}
