
using ServiceDesk.Identity.Application.Abstractions;
using ServiceDesk.Identity.Application.Features.Users.RemoveRoleFromUser;
using ServiceDesk.Identity.Domain.Roles;
using ServiceDesk.Identity.Domain.Users;

namespace ServiceDesk.Identity.Application.Tests;

public sealed class RemoveRoleFromUserHandlerTests
{
    [Fact]
    public async Task RemoveRole_ShouldSucceed()
    {
        // Arrange
        var user = new User("ana@empresa.com", "Ana García");
        var role = new Role("Admin", "Administrator");
        user.AssignRole(role);

        var unitOfWork = new FakeUnitOfWork();
        var handler = CreateHandler(user, role, unitOfWork);

        // Act
        await handler.HandleAsync(user.Id, role.Id);

        // Assert
        Assert.False(user.HasRole(role.Id));
        Assert.Empty(user.Roles);
        Assert.Equal(1, unitOfWork.SaveChangesCallCount);
    }

    [Fact]
    public async Task RemoveRole_ShouldRejectMissingUser()
    {
        var role = new Role("Admin", "Administrator");
        var unitOfWork = new FakeUnitOfWork();

        var handler = CreateHandler(null, role, unitOfWork);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => handler.HandleAsync(Guid.NewGuid(), role.Id));

        Assert.Equal(0, unitOfWork.SaveChangesCallCount);
    }

    [Fact]
    public async Task RemoveRole_ShouldRejectMissingRole()
    {
        var user = new User("ana@empresa.com", "Ana García");
        var unitOfWork = new FakeUnitOfWork();

        var handler = CreateHandler(user, null, unitOfWork);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => handler.HandleAsync(user.Id, Guid.NewGuid()));

        Assert.Equal(0, unitOfWork.SaveChangesCallCount);
    }

    [Fact]
    public async Task RemoveRole_ShouldRejectUnassignedRole()
    {
        var user = new User("ana@empresa.com", "Ana García");
        var role = new Role("Admin", "Administrator");
        var unitOfWork = new FakeUnitOfWork();

        var handler = CreateHandler(user, role, unitOfWork);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => handler.HandleAsync(user.Id, role.Id));

        Assert.Empty(user.Roles);
        Assert.Equal(0, unitOfWork.SaveChangesCallCount);
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public async Task RemoveRole_ShouldRejectEmptyIds(
        bool emptyUserId,
        bool emptyRoleId)
    {
        var user = new User("ana@empresa.com", "Ana García");
        var role = new Role("Admin", "Administrator");
        var unitOfWork = new FakeUnitOfWork();

        var handler = CreateHandler(user, role, unitOfWork);

        var userId = emptyUserId ? Guid.Empty : user.Id;
        var roleId = emptyRoleId ? Guid.Empty : role.Id;

        await Assert.ThrowsAsync<ArgumentException>(
            () => handler.HandleAsync(userId, roleId));

        Assert.Equal(0, unitOfWork.SaveChangesCallCount);
    }

    private static RemoveRoleFromUserHandler CreateHandler(
        User? user,
        Role? role,
        FakeUnitOfWork unitOfWork)
    {
        return new RemoveRoleFromUserHandler(
            new FakeUserRepository(user),
            new FakeRoleRepository(role),
            unitOfWork);
    }

    private sealed class FakeUserRepository : IUserRepository
    {
        private readonly User? _user;

        public FakeUserRepository(User? user)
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
                    ? _user : null);
        }

        public Task AddAsync(
            User user,
            CancellationToken cancellationToken = default)
        {
            throw new NotSupportedException();
        }
    }

    private sealed class FakeRoleRepository : IRoleRepository
    {
        private readonly Role? _role;

        public FakeRoleRepository(Role? role)
        {
            _role = role;
        }

        public Task<Role?> GetByIdAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult(
                _role?.Id == id ? _role : null);
        }

        public Task<Role?> GetByNameAsync(
            string name,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult(
                _role?.Name == name ? _role : null);
        }

        public Task AddAsync(
            Role role,
            CancellationToken cancellationToken = default)
        {
            throw new NotSupportedException();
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
