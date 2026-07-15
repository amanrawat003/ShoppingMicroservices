namespace NotificationService.DTOs;

public class NotificationDto
{
    public int Id { get; set; }

    public int OrderId { get; set; }

   // public string CustomerName { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;

    public DateTime CreatedOn { get; set; }
}