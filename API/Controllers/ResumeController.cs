using Application.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ResumeController : ControllerBase
{
    private readonly IResumeService _service;
    public ResumeController(IResumeService service) => _service = service;

    // POST api/resume/upload?userId=1
    [HttpPost("upload")]
    public async Task<IActionResult> Upload(int userId, IFormFile file)
    {
        if (file == null || file.Length == 0) return BadRequest("No file uploaded.");
        if (!file.FileName.EndsWith(".pdf")) return BadRequest("Only PDF files are allowed.");

        var result = await _service.UploadResumeAsync(userId, file);
        return Ok(result);
    }

    // GET api/resume/user/1
    [HttpGet("user/{userId}")]
    public async Task<IActionResult> GetByUser(int userId)
    {
        var resumes = await _service.GetUserResumesAsync(userId);
        return Ok(resumes);
    }

    // GET api/resume/5
    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var resume = await _service.GetResumeAsync(id);
        return resume == null ? NotFound() : Ok(resume);
    }
}