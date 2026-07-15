using AutoMapper;
using NotificationService.DTOs;
using NotificationService.Interfaces;
using Shared.Common.Exceptions;

namespace NotificationService.Services;

public class NotificationService : INotificationService
{
    private readonly INotificationRepository _repository;
    private readonly IMapper _mapper;

    public NotificationService(
        INotificationRepository repository,
        IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<List<NotificationDto>> GetAllAsync()
    {
        var notifications = await _repository.GetAllAsync();

        return _mapper.Map<List<NotificationDto>>(notifications);
    }

    public async Task<NotificationDto?> GetByIdAsync(int id)
    {
        var notification = await _repository.GetByIdAsync(id);

        if (notification == null)
            throw new NotFoundException("Notification not found.");

        return _mapper.Map<NotificationDto>(notification);
    }

    public async Task DeleteAsync(int id)
    {
        var notification = await _repository.GetByIdAsync(id);

        if (notification == null)
            throw new NotFoundException("Notification not found.");

        await _repository.DeleteAsync(notification);

        await _repository.SaveChangesAsync();
    }
}