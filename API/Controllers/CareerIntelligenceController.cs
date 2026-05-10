using Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CareerIntelligenceController : ControllerBase
{
    private readonly ICareerIntelligenceService _service;

    public CareerIntelligenceController(ICareerIntelligenceService service)
        => _service = service;

    // Full career intelligence report
    // POST api/careerintelligence/analyze/{resumeId}
    [HttpPost("analyze/{resumeId}")]
    public async Task<IActionResult> Analyze(int resumeId)
    {
        try
        {
            var result = await _service.GetCareerIntelligenceAsync(resumeId);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // View all matched jobs only
    // GET api/careerintelligence/jobs/{resumeId}
    [HttpGet("jobs/{resumeId}")]
    public async Task<IActionResult> GetJobs(int resumeId)
    {
        try
        {
            var result = await _service.GetMatchedJobsAsync(resumeId);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}