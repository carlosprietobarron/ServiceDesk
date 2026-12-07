
using ServiceDesk.Identity.Application.Abstractions;
using ServiceDesk.Identity.Domain.Users;

namespace ServiceDesk.Identity.Application.Features.Users.GetUserRoles;

public sealed class GetUserRolesHandler
{
    private readonly IUserRepository _userRepository;

    public GetUserRolesHandler(IUserRepository userRepository)
    {
        ArgumentNullException.ThrowIfNull(userRepository);
        _userRepository = userRepository;
    }

    public async Task<IReadOnlyCollection<Guid>?> HandleAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        if (userId == Guid.Empty)
        {
            throw new ArgumentException(
                "User ID cannot be empty.",
                nameof(userId));
        }

        var user = await _userRepository.GetByIdAsync(
            userId,
            cancellationToken);

        if (user is null)
            return null;

        return user.Roles
            .Select(userRole => userRole.RoleId)
            .ToArray();
    }
}
