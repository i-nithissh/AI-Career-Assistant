using Application.DTOs;
using Application.Services.Interfaces;
using Domain.Interfaces;

namespace Application.Services;

public class NotificationService : INotificationService
{
    private readonly INotificationRepository _repo;

    public NotificationService(INotificationRepository repo) => _repo = repo;

    public async Task<IEnumerable<NotificationDto>> GetUserNotificationsAsync(int userId)
    {
        var items = await _repo.GetByUserIdAsync(userId);
        return items.Select(n => new NotificationDto
        {
            Id = n.Id,
            Message = n.Message,
            IsRead = n.IsRead,
            CreatedAt = n.CreatedAt
        });
    }

    public async Task MarkAsReadAsync(int notificationId)
        => await _repo.MarkAsReadAsync(notificationId);
}