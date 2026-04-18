namespace DataAccess.Entities;

public class Template : BaseEntity
{
    public required string Title { get; set; }

    public string? Description { get; set; }

    public string? Content { get; set; }

    public string? FieldsJson { get; set; }

    public required DateTime CreatedAt { get; set; }

    public required DateTime UpdatedAt { get; set; }

    public ICollection<Document> Documents { get; set; } =
        [];
}
