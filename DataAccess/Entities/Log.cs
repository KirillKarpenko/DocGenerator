namespace DataAccess.Entities;

public class Log : BaseEntity
{
    public Guid? UserId { get; set; }

    public required string Action { get; set; }

    public string? Details { get; set; }

    public DateTime Timestamp { get; set; }

    public User? User { get; set; }
}
