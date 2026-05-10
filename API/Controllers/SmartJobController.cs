using Application.Services;
using Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SmartJobController : ControllerBase
{
    private readonly SmartJobMatchService _service;
    private readonly IJobApiClient _jobClient;

    public SmartJobController(
        SmartJobMatchService service,
        IJobApiClient jobClient)
    {
        _service = service;
        _jobClient = jobClient;
    }

    [HttpPost("suggest/{resumeId}")]
    public async Task<IActionResult> Suggest(int resumeId)
    {
        try
        {
            var result = await _service.SuggestJobsAsync(resumeId);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // Test all APIs directly
    // GET api/smartjob/test?search=angular
    [HttpGet("test")]
    public async Task<IActionResult> Test(string search = "angular")
    {
        var jobs = await _jobClient.FetchJobsAsync(search);
        return Ok(new
        {
            searchTerm = search,
            totalFound = jobs.Count,
            sources = jobs.GroupBy(j => j.Source)
                         .Select(g => new { source = g.Key, count = g.Count() }),
            jobs = jobs.Take(5) // show first 5 as preview
        });
    }
}