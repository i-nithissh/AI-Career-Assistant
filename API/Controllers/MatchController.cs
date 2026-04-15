using Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class MatchController : ControllerBase
{
    private readonly IMatchingService _service;
    public MatchController(IMatchingService service) => _service = service;

    // POST api/match?userId=1&resumeId=2
    [HttpPost]
    public async Task<IActionResult> Match(int userId, int resumeId)
    {
        var results = await _service.MatchJobsForResumeAsync(userId, resumeId);
        return Ok(results);
    }
}