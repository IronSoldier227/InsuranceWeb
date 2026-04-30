using ServiceDesk.API.DTOs.Notifications;

namespace ServiceDesk.API.Application.Services;

public interface INotificationService
{
    Task<IEnumerable<NotificationResponse>> GetAllAsync(string userId);
    Task<NotificationResponse> MarkAsReadAsync(int id, string userId);
    Task CreateAsync(string userId, string title, string message, string? reference = null);
}
