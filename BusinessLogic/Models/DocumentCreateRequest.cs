namespace BusinessLogic.Models;
public class DocumentCreateRequest
{
    public required Guid UserId { get; set; }

    public required Guid TemplateId { get; set; }

    public string? DataJson { get; set; }

    public required string Name { get; set; }
}
