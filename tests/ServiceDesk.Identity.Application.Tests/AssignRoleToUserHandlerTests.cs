
using ServiceDesk.Identity.Application.Abstractions;
using ServiceDesk.Identity.Application.Features.Users.AssignRoleToUser;
using ServiceDesk.Identity.Domain.Roles;
using ServiceDesk.Identity.Domain.Users;


namespace ServiceDesk.Identity.Application.Tests;

public sealed class AssignRoleToUserHandlerTests
{
    [Fact]
    public async Task AssignRole_ShouldSucceed()
    {
        var user = new User("ana@empresa.com", "Ana García");
        var role = new Role("Admin", "Administrator");

        var userRepository = new FakeUserRepository(user);
        var roleRepository = new FakeRoleRepository(role);
        var unitOfWork = new FakeUnitOfWork();

        var handler = new AssignRoleToUserHandler(
            userRepository, roleRepository, unitOfWork);

        await handler.HandleAsync(user.Id, role.Id);

        Assert.True(user.HasRole(role.Id));
        Assert.Equal(1, unitOfWork.SaveChangesCallCount);
    }

    [Fact]
    public async Task AssignRole_ShouldRejectMissingUser()
    {
        var role = new Role("Admin", "Administrator");
        var unitOfWork = new FakeUnitOfWork();

        var handler = new AssignRoleToUserHandler(
            new FakeUserRepository(),
            new FakeRoleRepository(role),
            unitOfWork);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => handler.HandleAsync(Guid.NewGuid(), role.Id));

        Assert.Equal(0, unitOfWork.SaveChangesCallCount);
    }

    [Fact]
    public async Task AssignRole_ShouldRejectMissingRole()
    {
        var user = new User("ana@empresa.com", "Ana García");
        var unitOfWork = new FakeUnitOfWork();

        var handler = new AssignRoleToUserHandler(
            new FakeUserRepository(user),
            new FakeRoleRepository(),
            unitOfWork);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => handler.HandleAsync(user.Id, Guid.NewGuid()));

        Assert.Equal(0, unitOfWork.SaveChangesCallCount);
    }

    [Fact]
    public async Task AssignRole_ShouldRejectDuplicateRole()
    {
        var user = new User("ana@empresa.com", "Ana García");
        var role = new Role("Admin", "Administrator");

        user.AssignRole(role);

        var unitOfWork = new FakeUnitOfWork();

        var handler = new AssignRoleToUserHandler(
            new FakeUserRepository(user),
            new FakeRoleRepository(role),
            unitOfWork);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => handler.HandleAsync(user.Id, role.Id));

        Assert.Single(user.Roles);
        Assert.Equal(0, unitOfWork.SaveChangesCallCount);
    }

    [Fact]
    public async Task AssignRole_ShouldRejectInactiveUser()
    {
        var user = new User("ana@empresa.com", "Ana García");
        var role = new Role("Admin", "Administrator");

        user.Deactivate();

        var unitOfWork = new FakeUnitOfWork();

        var handler = new AssignRoleToUserHandler(
            new FakeUserRepository(user),
            new FakeRoleRepository(role),
            unitOfWork);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => handler.HandleAsync(user.Id, role.Id));

        Assert.False(user.HasRole(role.Id));
        Assert.Equal(0, unitOfWork.SaveChangesCallCount);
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

    private sealed class FakeRoleRepository : IRoleRepository
    {
        private readonly Role? _role;

        public FakeRoleRepository(Role? role = null)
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
