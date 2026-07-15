using NotificationService.DTOs;

namespace NotificationService.Interfaces;

public interface INotificationService
{
    Task<List<NotificationDto>> GetAllAsync();

    Task<NotificationDto?> GetByIdAsync(int id);

    Task DeleteAsync(int id);
}