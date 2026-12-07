using ServiceDesk.Identity.Application.Abstractions;
using ServiceDesk.Identity.Application.Features.Roles.CreateRole;
using ServiceDesk.Identity.Domain.Roles;

namespace ServiceDesk.Identity.Application.Tests;

public sealed class CreateRoleHandlerTests
{
    [Fact]
    public async Task CreateRole_ShouldSucceed()
    {
        // Arrange
        var repository = new FakeRoleRepository();
        var unitOfWork = new FakeUnitOfWork();
        var handler = new CreateRoleHandler(repository, unitOfWork);

        // Act
        var role = await handler.HandleAsync(
            " Administrator ",
            "System administrator");

        // Assert
        Assert.Equal("Administrator", role.Name);
        Assert.Equal("System administrator", role.Description);
        Assert.Single(repository.Roles);
        Assert.Equal(1, unitOfWork.SaveChangesCallCount);
    }

    [Fact]
    public async Task CreateRole_ShouldRejectDuplicateName()
    {
        // Arrange
        var repository = new FakeRoleRepository();
        var unitOfWork = new FakeUnitOfWork();
        var handler = new CreateRoleHandler(repository, unitOfWork);

        await handler.HandleAsync("Administrator", "First role");

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => handler.HandleAsync(
                "Administrator",
                "Duplicate role"));

        Assert.Single(repository.Roles);
        Assert.Equal(1, unitOfWork.SaveChangesCallCount);
    }

    [Theory]
    [InlineData("", "Description")]
    [InlineData("Administrator", "")]
    [InlineData(" ", "Description")]
    public async Task CreateRole_ShouldRejectInvalidData(
        string name,
        string description)
    {
        // Arrange
        var repository = new FakeRoleRepository();
        var unitOfWork = new FakeUnitOfWork();
        var handler = new CreateRoleHandler(repository, unitOfWork);

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(
            () => handler.HandleAsync(name, description));

        Assert.Empty(repository.Roles);
        Assert.Equal(0, unitOfWork.SaveChangesCallCount);
    }

    private sealed class FakeRoleRepository : IRoleRepository
    {
        public List<Role> Roles { get; } = new();

        public Task<Role?> GetByIdAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult(
                Roles.FirstOrDefault(role => role.Id == id));
        }

        public Task<Role?> GetByNameAsync(
            string name,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult(
                Roles.FirstOrDefault(role => role.Name == name));
        }

        public Task AddAsync(
            Role role,
            CancellationToken cancellationToken = default)
        {
            Roles.Add(role);
            return Task.CompletedTask;
        }
    }

    private sealed class FakeUnitOfWork : IUnitOfWork
    {
        public int SaveChangesCallCount { get; private set; }

        public Task<int> SaveChangesAsync(
            CancellationToken cancellationToken = default)
        {
            SaveChangesCallCount++;
            return Task.FromResult(1);
        }
    }
}
