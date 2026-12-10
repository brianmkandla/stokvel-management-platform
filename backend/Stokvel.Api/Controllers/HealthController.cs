using Microsoft.AspNetCore.Mvc;

namespace Stokvel.Api.Controllers;

[ApiController]
[Route("api/v1/health")]
public class HealthController : ControllerBase
{
    private readonly IConfiguration _configuration;

    public HealthController(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    [HttpGet(Name = "HealthCheck")]
    public IActionResult Get()
    {
        return Ok(new
        {
            status = "Healthy",
            application = _configuration["Application:Name"]
        });
    }
}