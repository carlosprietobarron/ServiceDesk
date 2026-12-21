
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Npgsql;
using ServiceDesk.Identity.Application.Features.Users.CreateUser;
using ServiceDesk.Identity.Infrastructure.Persistence;
using ServiceDesk.Identity.Infrastructure.Persistence.Configurations;
using ServiceDesk.Identity.Infrastructure.Persistence.UnitOfWork;
using ServiceDesk.Identity.Infrastructure.Persistence.Repositories;
using ServiceDesk.Identity.Domain.Roles;
using ServiceDesk.Identity.Domain.Users;

namespace ServiceDesk.Identity.IntegrationTests;

public sealed class UserPersistenceTests
{
    [Fact]
    public async Task AddsPasswordHashToAnExistingUser()
    {
        // Arrange: Read connection string from User Secrets
        var configuration = new ConfigurationBuilder()
            .AddUserSecrets("b31f90ca-8614-430b-bd73-9f54ef7cc723")
            .AddEnvironmentVariables()
            .Build();

        var connectionString =
            configuration.GetConnectionString("Identity");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Missing ConnectionStrings:Identity.");
        }

        await using var connection =
            new NpgsqlConnection(connectionString);

        await connection.OpenAsync();

        var options =
            new DbContextOptionsBuilder<IdentityDbContext>()
                .UseNpgsql(connection)
                .Options;

        await using var transaction =
            await connection.BeginTransactionAsync();

        var email = $"test-{Guid.NewGuid():N}@empresa.com";

        Guid userId;

        // Act: Create and persist a user
        await using (var writeContext = new IdentityDbContext(options))
        {
            await writeContext.Database.UseTransactionAsync(transaction);

            var repository = new UserRepository(writeContext);
            var unitOfWork = new EfUnitOfWork(writeContext);

            var handler = new CreateUserHandler(
                repository,
                unitOfWork);

            var user = await handler.HandleAsync(
                email,
                "Usuario de integración");

            userId = user.Id;
        }

        const string password = "Integration-test-credential!42";
        var hasher = new PasswordHasher<User>();

        await using (var credentialsContext = new IdentityDbContext(options))
        {
            await credentialsContext.Database.UseTransactionAsync(transaction);

            var existingUser = await credentialsContext.Users
                .SingleAsync(user => user.Id == userId);
            var passwordHash = credentialsContext.Entry(existingUser)
                .Property<string?>(UserConfiguration.PasswordHashProperty);

            Assert.Null(passwordHash.CurrentValue);
            passwordHash.CurrentValue = hasher.HashPassword(existingUser, password);

            await credentialsContext.SaveChangesAsync();
        }

        // Reload the profile and hash from the same row.
        await using (var readContext = new IdentityDbContext(options))
        {
            await readContext.Database.UseTransactionAsync(transaction);

            var loaded = await readContext.Users
                .SingleAsync(user => user.Id == userId);
            var storedHash = readContext.Entry(loaded)
                .Property<string?>(UserConfiguration.PasswordHashProperty)
                .CurrentValue;

            Assert.NotNull(storedHash);
            Assert.NotEqual(password, storedHash);
            Assert.Equal(PasswordVerificationResult.Success,
                hasher.VerifyHashedPassword(loaded, storedHash, password));
            Assert.Equal(PasswordVerificationResult.Failed,
                hasher.VerifyHashedPassword(loaded, storedHash, password + "wrong"));

            Assert.Equal(email, loaded.CorporateEmail);
            Assert.Equal("Usuario de integración", loaded.DisplayName);
            Assert.True(loaded.IsActive);
        }

        // Cleanup: Discard test data
        await transaction.RollbackAsync();
    }


    [Fact]
    public async Task SavesAndLoadsUserWithAssignedRole()
    {
        // Arrange: Load database configuration
        var configuration = new ConfigurationBuilder()
            .AddUserSecrets("b31f90ca-8614-430b-bd73-9f54ef7cc723")
            .AddEnvironmentVariables()
            .Build();

        var connectionString =
            configuration.GetConnectionString("Identity");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Missing ConnectionStrings:Identity.");
        }

        await using var connection =
            new NpgsqlConnection(connectionString);

        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<IdentityDbContext>()
            .UseNpgsql(connection)
            .Options;

        await using var transaction =
            await connection.BeginTransactionAsync();

        var email = $"test-{Guid.NewGuid():N}@empresa.com";
        var roleName = $"TestRole-{Guid.NewGuid():N}";

        Guid userId;
        Guid roleId;

        // Act: Create user, role and assignment
        await using (var writeContext = new IdentityDbContext(options))
        {
            await writeContext.Database.UseTransactionAsync(transaction);

            var user = new User(email, "Usuario con rol");
            var role = new Role(roleName, "Integration test role");

            user.AssignRole(role);

            userId = user.Id;
            roleId = role.Id;

            writeContext.Users.Add(user);
            writeContext.Roles.Add(role);

            await writeContext.SaveChangesAsync();
        }

        // Assert: Load assignments using another DbContext
        await using (var readContext = new IdentityDbContext(options))
        {
            await readContext.Database.UseTransactionAsync(transaction);

            var loadedUser = await readContext.Users
                .AsNoTracking()
                .Include(user => user.Roles)
                .SingleAsync(user => user.Id == userId);

            Assert.Equal(email, loadedUser.CorporateEmail);
            Assert.True(loadedUser.HasRole(roleId));

            var assignment = Assert.Single(loadedUser.Roles);

            Assert.Equal(userId, assignment.UserId);
            Assert.Equal(roleId, assignment.RoleId);
        }

        // Cleanup
        await transaction.RollbackAsync();
    }

}
