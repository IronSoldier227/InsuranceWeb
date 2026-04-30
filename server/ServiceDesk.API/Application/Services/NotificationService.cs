using Microsoft.EntityFrameworkCore;
using ServiceDesk.API.Data;
using ServiceDesk.API.Domain;
using ServiceDesk.API.DTOs.Notifications;
using ServiceDesk.API.Application.Mapping;

namespace ServiceDesk.API.Application.Services;

public class NotificationService : INotificationService
{
    private readonly AppDbContext _dbContext;
    private readonly ILogger<NotificationService> _logger;

    public NotificationService(AppDbContext dbContext, ILogger<NotificationService> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task<IEnumerable<NotificationResponse>> GetAllAsync(string userId)
    {
        return await _dbContext.Notifications
            .Where(n => n.UserId == userId)
            .OrderByDescending(n => n.CreatedAt)
            .Select(n => n.ToResponse())
            .ToListAsync();
    }

    public async Task<NotificationResponse> MarkAsReadAsync(int id, string userId)
    {
        var notification = await _dbContext.Notifications
            .FirstOrDefaultAsync(n => n.Id == id && n.UserId == userId);

        if (notification == null)
        {
            throw new KeyNotFoundException("Notification not found.");
        }

        notification.IsRead = true;
        await _dbContext.SaveChangesAsync();

        return notification.ToResponse();
    }

    public async Task CreateAsync(string userId, string title, string message, string? reference = null)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            _logger.LogWarning("Notification was not created because userId is missing. Title: {Title}", title);
            return;
        }

        var notification = new Notification
        {
            UserId = userId,
            Title = title,
            Message = message,
            Reference = reference,
            IsRead = false,
            CreatedAt = DateTimeOffset.UtcNow,
        };

        _dbContext.Notifications.Add(notification);

        try
        {
            await _dbContext.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Failed to save notification for user {UserId}. Title: {Title}", userId, title);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error while creating notification for user {UserId}. Title: {Title}", userId, title);
        }
    }
}
