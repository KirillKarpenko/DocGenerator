namespace DataAccess.Entities;

public class User : BaseEntity
{
    public required string Email { get; set; }

    public required string Password { get; set; }

    public required string Username { get; set; }

    public required Role Role { get; set; }

    public required DateTime CreatedAt { get; set; }

    public required DateTime UpdatedAt { get; set; }

    public ICollection<Document> Documents { get; set; } =
        [];

    public ICollection<Log> Logs { get; set; } =
        [];
}

public enum Role
{
    Admin,
    User,
}
