using Microsoft.AspNetCore.Mvc;

namespace ParcelaFacil.Api.Controllers;

// Rota simples para saber se a API está no ar.
[ApiController]
[Route("api/health")]
public class HealthController : ControllerBase
{
    // GET /api/health → responde "ok"
    [HttpGet]
    public IActionResult Get()
    {
        return Ok("ok");
    }
}
