namespace DataAccess.Entities;

public class Document : BaseEntity
{
    public required Guid UserId { get; set; }

    public required Guid TemplateId { get; set; }

    public string? DataJson { get; set; }

    public required string Name { get; set; }

    public required DateTime CreatedAt { get; set; }

    public required DateTime UpdatedAt { get; set; }

    public User? User { get; set; }

    public Template? Template { get; set; }
}
