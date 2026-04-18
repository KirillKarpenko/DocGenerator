namespace BusinessLogic.Models;

public class TemplateCreateRequest
{
    public required string Title { get; set; }

    public string? Description { get; set; }

    public required string Content { get; set; }

    public string? FieldsJson { get; set; }
}
