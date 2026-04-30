using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using ServiceDesk.API.Application.Services;
using ServiceDesk.API.Data;
using ServiceDesk.API.Domain;
using Xunit;

namespace ServiceDesk.API.Tests;

public class NotificationServiceTests : IDisposable
{
    private readonly AppDbContext _dbContext;
    private readonly NotificationService _service;

    public NotificationServiceTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _dbContext = new AppDbContext(options);
        _service = new NotificationService(_dbContext, NullLogger<NotificationService>.Instance);
    }

    [Fact]
    public async Task CreateAsync_AddsNotificationToDatabase()
    {
        await _service.CreateAsync("user-1", "Заявка подтверждена", "Ваша заявка принята", "/claims/1");

        var notification = await _dbContext.Notifications.SingleAsync();

        Assert.Equal("user-1", notification.UserId);
        Assert.Equal("Заявка подтверждена", notification.Title);
        Assert.Equal("Ваша заявка принята", notification.Message);
        Assert.False(notification.IsRead);
        Assert.Equal("/claims/1", notification.Reference);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsOnlyUserNotifications()
    {
        _dbContext.Notifications.Add(new Notification
        {
            UserId = "user-1",
            Title = "Проверка",
            Message = "Сообщение 1",
            Reference = "/claims/1",
            IsRead = false,
            CreatedAt = DateTimeOffset.UtcNow,
        });
        _dbContext.Notifications.Add(new Notification
        {
            UserId = "user-2",
            Title = "Другой пользователь",
            Message = "Сообщение 2",
            Reference = "/claims/2",
            IsRead = false,
            CreatedAt = DateTimeOffset.UtcNow.AddMinutes(-1),
        });
        await _dbContext.SaveChangesAsync();

        var notifications = await _service.GetAllAsync("user-1");

        Assert.Single(notifications);
        Assert.Equal("Проверка", notifications.First().Title);
    }

    [Fact]
    public async Task MarkAsReadAsync_MarksNotificationRead()
    {
        var notification = new Notification
        {
            UserId = "user-1",
            Title = "Уведомление",
            Message = "Текст",
            Reference = "/claims/1",
            IsRead = false,
            CreatedAt = DateTimeOffset.UtcNow,
        };

        _dbContext.Notifications.Add(notification);
        await _dbContext.SaveChangesAsync();

        var result = await _service.MarkAsReadAsync(notification.Id, "user-1");

        Assert.True(result.IsRead);
        var stored = await _dbContext.Notifications.FindAsync(notification.Id);
        Assert.True(stored!.IsRead);
    }

    public void Dispose()
    {
        _dbContext.Dispose();
    }
}
