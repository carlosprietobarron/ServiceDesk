
using ServiceDesk.Identity.Domain.Roles;


namespace ServiceDesk.Identity.Domain.Users;

public sealed class User
{
    public Guid Id { get; private set; }
    public string CorporateEmail { get; private set; }
    public string DisplayName { get; private set; }
    public bool IsActive { get; private set; }
    private readonly List<UserRole> _roles = new();

    public IReadOnlyCollection<UserRole> Roles =>
        _roles.AsReadOnly();

    public User(string corporateEmail, string displayName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(corporateEmail);
        ArgumentException.ThrowIfNullOrWhiteSpace(displayName);

        Id = Guid.NewGuid();
        CorporateEmail = corporateEmail.Trim().ToLowerInvariant();
        DisplayName = displayName.Trim();
        IsActive = true;
    }

    public void UpdateProfile(string displayName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(displayName);
        DisplayName = displayName.Trim();
    }

    public void Deactivate()
    {
        IsActive = false;
    }

    public void Activate()
    {
        IsActive = true;
    }

    //metodos para manejar roles

    public void AssignRole(Role role)
    {
        ArgumentNullException.ThrowIfNull(role);

        if (!IsActive)
            throw new InvalidOperationException(
                "Cannot assign roles to an inactive user.");

        if (_roles.Any(userRole => userRole.RoleId == role.Id))
            throw new InvalidOperationException(
                "The user already has this role.");

        _roles.Add(new UserRole(Id, role.Id));
    }

    public void RemoveRole(Role role)
    {
        ArgumentNullException.ThrowIfNull(role);

        var userRole = _roles.FirstOrDefault(
            userRole => userRole.RoleId == role.Id);

        if (userRole is null)
            throw new InvalidOperationException(
                "The user does not have this role.");

        _roles.Remove(userRole);
    }

    public bool HasRole(Guid roleId)
    {
        return _roles.Any(userRole =>
            userRole.RoleId == roleId);
    }

}
