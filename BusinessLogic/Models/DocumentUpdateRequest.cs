namespace BusinessLogic.Models;
public class DocumentUpdateRequest
{
    public required Guid Id { get; set; }

    public required Guid UserId { get; set; }

    public required string Name { get; set; }

    public string? DataJson { get; set; }
}
