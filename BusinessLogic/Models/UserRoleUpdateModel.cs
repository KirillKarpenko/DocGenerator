using DataAccess.Entities;

namespace BusinessLogic.Models;
public class UserRoleUpdateModel
{
    public required Guid UserId { get; set; }

    public required Role NewRole { get; set; }
}
