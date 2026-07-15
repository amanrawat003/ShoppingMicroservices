using NotificationService.Models;

namespace NotificationService.Interfaces;

public interface INotificationRepository
{
    Task<List<Notification>> GetAllAsync();

    Task<Notification?> GetByIdAsync(int id);

    Task AddAsync(Notification notification);

    Task DeleteAsync(Notification notification);

    Task SaveChangesAsync();
}