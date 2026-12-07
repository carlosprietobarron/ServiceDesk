
using ServiceDesk.Identity.Application.Abstractions;
using ServiceDesk.Identity.Application.Features.Users.GetUserById;
using ServiceDesk.Identity.Domain.Users;

namespace ServiceDesk.Identity.Application.Tests;

public sealed class GetUserByIdHandlerTests
{
    [Fact]
    public async Task GetUserById_ShouldReturnExistingUser()
    {
        // Arrange
        var user = new User("ana@empresa.com", "Ana García");
        var repository = new FakeUserRepository(user);
        var handler = new GetUserByIdHandler(repository);

        // Act
        var result = await handler.HandleAsync(user.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(user.Id, result.Id);
        Assert.Equal("ana@empresa.com", result.CorporateEmail);
        Assert.Equal("Ana García", result.DisplayName);
    }

    [Fact]
    public async Task GetUserById_ShouldReturnNullWhenUserDoesNotExist()
    {
        // Arrange
        var repository = new FakeUserRepository();
        var handler = new GetUserByIdHandler(repository);

        // Act
        var result = await handler.HandleAsync(Guid.NewGuid());

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetUserById_ShouldRejectEmptyId()
    {
        // Arrange
        var repository = new FakeUserRepository();
        var handler = new GetUserByIdHandler(repository);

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
