namespace BusinessLogic.Models
{
    public class TemplateDto : BaseDto
    {
        public required string Title { get; set; }

        public string? Description { get; set; }

        public string? Content { get; set; }

        public string? FieldsJson { get; set; }

        public DateTime? CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}
