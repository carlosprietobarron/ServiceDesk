
using ServiceDesk.Identity.Application.Abstractions;

namespace ServiceDesk.Identity.Application.Features.Users.RemoveRoleFromUser;

public sealed class RemoveRoleFromUserHandler
{
    private readonly IUserRepository _userRepository;
    private readonly IRoleRepository _roleRepository;
    private readonly IUnitOfWork _unitOfWork;

    public RemoveRoleFromUserHandler(
        IUserRepository userRepository,
        IRoleRepository roleRepository,
        IUnitOfWork unitOfWork)
    {
        ArgumentNullException.ThrowIfNull(userRepository);
        ArgumentNullException.ThrowIfNull(roleRepository);
        ArgumentNullException.ThrowIfNull(unitOfWork);

        _userRepository = userRepository;
        _roleRepository = roleRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task HandleAsync(
        Guid userId,
        Guid roleId,
        CancellationToken cancellationToken = default)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException(
                "User ID cannot be empty.", nameof(userId));

        if (roleId == Guid.Empty)
            throw new ArgumentException(
                "Role ID cannot be empty.", nameof(roleId));

        var user = await _userRepository.GetByIdAsync(
            userId, cancellationToken);

        if (user is null)
            throw new InvalidOperationException(
                "User not found.");

        var role = await _roleRepository.GetByIdAsync(
            roleId, cancellationToken);

        if (role is null)
            throw new InvalidOperationException(
                "Role not found.");

        user.RemoveRole(role);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
