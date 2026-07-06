using Microsoft.AspNetCore.Mvc;

namespace CrefisaKafka.Api.Controllers;

[ApiController]
[Route("api/health")]
public sealed class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            status = "ok",
            message = "API didatica no ar. Se Kafka e SQL Server estiverem rodando, o fluxo completo funciona."
        });
    }
}
