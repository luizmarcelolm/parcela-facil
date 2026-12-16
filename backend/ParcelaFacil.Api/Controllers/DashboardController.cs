using Microsoft.AspNetCore.Mvc;
using ParcelaFacil.Api.Services;

namespace ParcelaFacil.Api.Controllers;

[ApiController]
[Route("api/dashboard")]
public class DashboardController : ControllerBase
{
    private readonly DashboardService _dashboardService;

    public DashboardController(DashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    // GET /api/dashboard?periodo=mes → números do dashboard (dia, semana, mes, ano)
    [HttpGet]
    public async Task<IActionResult> Obter([FromQuery] string? periodo)
    {
        try
        {
            var dashboard = await _dashboardService.ObterAsync(periodo, DateTime.UtcNow);
            return Ok(dashboard);
        }
        catch (RegraDeNegocioException erro)
        {
            return BadRequest(new { mensagem = erro.Message });
        }
    }
}
