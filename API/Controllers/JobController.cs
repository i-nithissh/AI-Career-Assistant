using Application.DTOs;
using Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class JobController : ControllerBase
{
    private readonly IJobService _service;
    public JobController(IJobService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllJobsAsync());

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var job = await _service.GetJobByIdAsync(id);
        return job == null ? NotFound() : Ok(job);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateJobDto dto)
    {
        var job = await _service.CreateJobAsync(dto);
        return Ok(job);
    }
}