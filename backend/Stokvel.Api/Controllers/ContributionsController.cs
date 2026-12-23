using Microsoft.AspNetCore.Mvc;
using Stokvel.Api.Services;

namespace Stokvel.Api.Controllers;

[ApiController]
[Route("api/v1/contributions")]
public class ContributionsController : ControllerBase
{
    private readonly IContributionService _contributionService;

    public ContributionsController(IContributionService contributionService)
    {
        _contributionService = contributionService;
    }

    [HttpGet("total")]
    public IActionResult GetTotal([FromQuery] List<decimal> contributionAmounts)
    {
        var result = _contributionService.CalculateTotalContributions(contributionAmounts);

        return Ok(new { total = result });
    }
}