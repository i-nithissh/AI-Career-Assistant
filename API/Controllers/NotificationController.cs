using Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NotificationController : ControllerBase
{
    private readonly INotificationService _service;
    public NotificationController(INotificationService service) => _service = service;

    [HttpGet("{userId}")]
    public async Task<IActionResult> Get(int userId)
        => Ok(await _service.GetUserNotificationsAsync(userId));

    [HttpPut("{id}/read")]
    public async Task<IActionResult> MarkRead(int id)
    {
        await _service.MarkAsReadAsync(id);
        return NoContent();
    }
}