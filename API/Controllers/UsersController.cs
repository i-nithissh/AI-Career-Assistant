using Application.DTOs;
using Domain.Entities;
using Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserRepository _repo;
    public UsersController(IUserRepository repo) => _repo = repo;

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateUserDto dto)
    {
        var existing = await _repo.GetByEmailAsync(dto.Email);
        if (existing != null) return BadRequest("Email already registered.");

        var user = await _repo.AddAsync(new User { Name = dto.Name, Email = dto.Email });
        return Ok(new UserDto { Id = user.Id, Name = user.Name, Email = user.Email });
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var users = await _repo.GetAllAsync();
        var userDtos = users.Select(user => new UserDto
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email
        });
        return Ok(userDtos);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var user = await _repo.GetByIdAsync(id);
        return user == null ? NotFound() : Ok(new UserDto
            { Id = user.Id, Name = user.Name, Email = user.Email });
    }
}