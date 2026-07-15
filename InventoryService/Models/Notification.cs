namespace NotificationService.Models;

public class Notification
{
    public int Id { get; set; }

    public int OrderId { get; set; }

    //public string CustomerName { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;

    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
}