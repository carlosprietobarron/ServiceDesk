
namespace ServiceDesk.Identity.Domain.Users;

public sealed class UserRole
{
    public Guid UserId { get; private set; }
    public Guid RoleId { get; private set; }

    private UserRole()
    {
        // Constructor para EF Core.
    }

    internal UserRole(Guid userId, Guid roleId)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException(
                "UserId cannot be empty.", nameof(userId));

        if (roleId == Guid.Empty)
            throw new ArgumentException(
                "RoleId cannot be empty.", nameof(roleId));

        UserId = userId;
        RoleId = roleId;
    }
}
