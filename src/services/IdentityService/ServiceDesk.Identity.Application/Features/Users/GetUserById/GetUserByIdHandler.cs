
using ServiceDesk.Identity.Application.Abstractions;
using ServiceDesk.Identity.Domain.Users;

namespace ServiceDesk.Identity.Application.Features.Users.GetUserById;

public sealed class GetUserByIdHandler
{
    private readonly IUserRepository _userRepository;

    public GetUserByIdHandler(IUserRepository userRepository)
    {
        ArgumentNullException.ThrowIfNull(userRepository);
        _userRepository = userRepository;
    }

    public async Task<User?> HandleAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        if (userId == Guid.Empty)
        {
            throw new ArgumentException(
                "User ID cannot be empty.",
                nameof(userId));
        }

        return await _userRepository.GetByIdAsync(
            userId,
            cancellationToken);
    }
}
