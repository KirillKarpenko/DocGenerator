using DataAccess.Entities;

namespace BusinessLogic.Models;
public class UserDto : BaseDto
{
    public required string Email { get; set; }

    public required string Username { get; set; }

    public required Role Role { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}
