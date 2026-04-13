using Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ResumeTailorController : ControllerBase
{
    private readonly IResumeTailorService _service; // ← interface not concrete class

    public ResumeTailorController(IResumeTailorService service) => _service = service;

    // GET api/resumetailor?resumeId=1&jobId=2
    [HttpGet]
    public async Task<IActionResult> Tailor(int resumeId, int jobId)
    {
        var result = await _service.TailorResumeAsync(resumeId, jobId);
        return Ok(result);
    }
}