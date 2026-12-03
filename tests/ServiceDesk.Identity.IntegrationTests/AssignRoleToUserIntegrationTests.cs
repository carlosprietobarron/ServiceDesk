
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Npgsql;
using ServiceDesk.Identity.Application.Features.Users.AssignRoleToUser;
using ServiceDesk.Identity.Domain.Roles;
using ServiceDesk.Identity.Domain.Users;
using ServiceDesk.Identity.Infrastructure.Persistence;
using ServiceDesk.Identity.Infrastructure.Persistence.Repositories;
using ServiceDesk.Identity.Infrastructure.Persistence.UnitOfWork;

namespace ServiceDesk.Identity.IntegrationTests;

public sealed class AssignRoleToUserIntegrationTests
{
    [Fact]
    public async Task AssignRole_ShouldPersistAndRejectDuplicate()
    {
        // Arrange: Read the connection string
        var configuration = new ConfigurationBuilder()
            .AddUserSecrets("b31f90ca-8614-430b-bd73-9f54ef7cc723")
            .AddEnvironmentVariables()
            .Build();

        var connectionString =
            configuration.GetConnectionString("Identity");

        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException(
                "Missing ConnectionStrings:Identity.");

        await using var connection =
            new NpgsqlConnection(connectionString);

        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<IdentityDbContext>()
            .UseNpgsql(connection)
            .Options;

        await using var transaction =
            await connection.BeginTransactionAsync();

        var user = new User(
            $"test-{Guid.NewGuid():N}@empresa.com",
            "Usuario con rol");

        var role = new Role(
            $"TestRole-{Guid.NewGuid():N}",
            "Integration test role");

        // Save the user and role before assigning them
        await using (var setupContext = new IdentityDbContext(options))
        {
            await setupContext.Database.UseTransactionAsync(transaction);

            setupContext.Users.Add(user);
            setupContext.Roles.Add(role);

            await setupContext.SaveChangesAsync();
        }

        // Act: Assign role using the real handler and repositories
        await using (var assignContext = new IdentityDbContext(options))
        {
            await assignContext.Database.UseTransactionAsync(transaction);

            var handler = new AssignRoleToUserHandler(
                new UserRepository(assignContext),
                new RoleRepository(assignContext),
                new EfUnitOfWork(assignContext));

            await handler.HandleAsync(user.Id, role.Id);
        }

        // Assert: Read the assignment from PostgreSQL
        await using (var verifyContext = new IdentityDbContext(options))
        {
            await verifyContext.Database.UseTransactionAsync(transaction);

            var loadedUser = await verifyContext.Users
                .AsNoTracking()
                .Include(u => u.Roles)
                .SingleAsync(u => u.Id == user.Id);

            Assert.True(loadedUser.HasRole(role.Id));
            Assert.Single(loadedUser.Roles);
        }

        // Assert: The handler rejects a duplicate persisted assignment
        await using (var duplicateContext = new IdentityDbContext(options))
        {
            await duplicateContext.Database.UseTransactionAsync(transaction);

            var handler = new AssignRoleToUserHandler(
                new UserRepository(duplicateContext),
                new RoleRepository(duplicateContext),
                new EfUnitOfWork(duplicateContext));

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => handler.HandleAsync(user.Id, role.Id));
        }

        // Cleanup: Discard all test data
        await transaction.RollbackAsync();
    }
}
