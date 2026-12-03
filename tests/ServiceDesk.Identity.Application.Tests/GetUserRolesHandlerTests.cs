
using ServiceDesk.Identity.Application.Abstractions;
using ServiceDesk.Identity.Application.Features.Users.GetUserRoles;
using ServiceDesk.Identity.Domain.Roles;
using ServiceDesk.Identity.Domain.Users;

namespace ServiceDesk.Identity.Application.Tests;

public sealed class GetUserRolesHandlerTests
{
    [Fact]
    public async Task GetUserRoles_ShouldReturnAssignedRoles()
    {
        // Arrange
        var user = new User("ana@empresa.com", "Ana García");

        var adminRole = new Role("Admin", "Administrator");
        var technicianRole = new Role("Technician", "Technician role");

        user.AssignRole(adminRole);
        user.AssignRole(technicianRole);

        var handler = new GetUserRolesHandler(
            new FakeUserRepository(user));

        // Act
        var result = await handler.HandleAsync(user.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count);
        Assert.Contains(adminRole.Id, result);
        Assert.Contains(technicianRole.Id, result);
    }

    [Fact]
    public async Task GetUserRoles_ShouldReturnEmptyCollection()
    {
        // Arrange
        var user = new User("ana@empresa.com", "Ana García");

        var handler = new GetUserRolesHandler(
            new FakeUserRepository(user));

        // Act
        var result = await handler.HandleAsync(user.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }

    [Fact]
    public async Task GetUserRoles_ShouldReturnNullForMissingUser()
    {
        // Arrange
        var handler = new GetUserRolesHandler(
            new FakeUserRepository());

        // Act
        var result = await handler.HandleAsync(Guid.NewGuid());

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetUserRoles_ShouldRejectEmptyId()
    {
        // Arrange
        var handler = new GetUserRolesHandler(
            new FakeUserRepository());

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(
            () => handler.HandleAsync(Guid.Empty));
    }

    private sealed class FakeUserRepository : IUserRepository
    {
        private readonly User? _user;

        public FakeUserRepository(User? user = null)
        {
            _user = user;
        }

        public Task<User?> GetByIdAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult(
                _user?.Id == id ? _user : null);
        }

        public Task<User?> GetByEmailAsync(
            string corporateEmail,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult(
                _user?.CorporateEmail == corporateEmail
                    ? _user
                    : null);
        }

        public Task AddAsync(
            User user,
            CancellationToken cancellationToken = default)
        {
            throw new NotSupportedException();
        }
    }
}
