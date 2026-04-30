using ServiceDesk.API.Domain;
using ServiceDesk.API.DTOs.Notifications;

namespace ServiceDesk.API.Application.Mapping;

public static class NotificationMapping
{
    public static NotificationResponse ToResponse(this Notification notification)
    {
        return new NotificationResponse
        {
            Id = notification.Id,
            Title = notification.Title,
            Message = notification.Message,
            Reference = notification.Reference,
            IsRead = notification.IsRead,
            CreatedAt = notification.CreatedAt,
        };
    }
}
