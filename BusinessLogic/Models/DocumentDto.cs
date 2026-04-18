namespace BusinessLogic.Models;
public class DocumentDto : BaseDto
{
    public required Guid UserId { get; set; }

    public required Guid TemplateId { get; set; }

    public string? TemplateContent { get; set; }

    public string? DataJson { get; set; }

    public required string Name { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }
}
