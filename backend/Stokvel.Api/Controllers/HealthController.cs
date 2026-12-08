using Microsoft.AspNetCore.Mvc;

namespace Stokvel.Api.Controllers;

[ApiController]
[Route("api/v1/health")]
public class HealthController : ControllerBase
{
    [HttpGet(Name = "HealthCheck")]
    public IActionResult Get()
    {
        return Ok(new
        {
            status = "Healthy",
            application = "Stokvel Management Platform"
        });
    }
}