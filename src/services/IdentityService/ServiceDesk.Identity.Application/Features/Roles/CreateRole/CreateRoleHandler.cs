
using ServiceDesk.Identity.Application.Abstractions;
using ServiceDesk.Identity.Domain.Roles;

namespace ServiceDesk.Identity.Application.Features.Roles.CreateRole;

public sealed class CreateRoleHandler
{
    private readonly IRoleRepository _roleRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateRoleHandler(
        IRoleRepository roleRepository,
        IUnitOfWork unitOfWork)
    {
        ArgumentNullException.ThrowIfNull(roleRepository);
        ArgumentNullException.ThrowIfNull(unitOfWork);

        _roleRepository = roleRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Role> HandleAsync(
        string name,
        string description,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(description);

        var normalizedName = name.Trim();

        var existingRole = await _roleRepository.GetByNameAsync(
            normalizedName,
            cancellationToken);

        if (existingRole is not null)
        {
            throw new InvalidOperationException(
                "A role with this name already exists.");
        }

        var role = new Role(normalizedName, description);

        await _roleRepository.AddAsync(role, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return role;
    }
}
