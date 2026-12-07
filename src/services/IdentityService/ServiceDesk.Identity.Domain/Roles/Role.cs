
namespace ServiceDesk.Identity.Domain.Roles;

public sealed class Role
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public string Description { get; private set; }

    public Role(string name, string description)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(description);

        Id = Guid.NewGuid();
        Name = name.Trim();
        Description = description.Trim();
    }
}
