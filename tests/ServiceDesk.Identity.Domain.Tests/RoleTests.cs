
using ServiceDesk.Identity.Domain.Roles;

namespace ServiceDesk.Identity.Domain.Tests;

public sealed class RoleTests
{
    [Fact]
    public void NewRole_ShouldHaveValidId()
    {
        // Arrange & Act
        var role = new Role(
            "Admin",
            "System administrator");

        // Assert
        Assert.NotEqual(Guid.Empty, role.Id);
    }

    [Fact]
    public void NewRole_ShouldTrimName()
    {
        // Arrange & Act
        var role = new Role(
            "  Agent  ",
            "Service desk agent");

        // Assert
        Assert.Equal("Agent", role.Name);
    }

    [Fact]
    public void NewRole_WithEmptyName_ShouldThrowException()
    {
        // Arrange & Act & Assert
        Assert.Throws<ArgumentException>(
            () => new Role("", "Description"));
    }
}
