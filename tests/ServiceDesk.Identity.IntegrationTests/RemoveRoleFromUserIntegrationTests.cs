
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Npgsql;
using ServiceDesk.Identity.Application.Features.Users.RemoveRoleFromUser;
using ServiceDesk.Identity.Domain.Roles;
using ServiceDesk.Identity.Domain.Users;
using ServiceDesk.Identity.Infrastructure.Persistence;
using ServiceDesk.Identity.Infrastructure.Persistence.Repositories;
using ServiceDesk.Identity.Infrastructure.Persistence.UnitOfWork;

namespace ServiceDesk.Identity.IntegrationTests;

public sealed class RemoveRoleFromUserIntegrationTests
{
    [Fact]
    public async Task RemoveRole_ShouldPersistWithoutDeletingUserOrRole()
    {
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
            "Usuario de integración");

        var role = new Role(
            $"TestRole-{Guid.NewGuid():N}",
            "Integration test role");

        user.AssignRole(role);

        // Arrange: Save user, role and assignment
        await using (var setupContext = new IdentityDbContext(options))
        {
            await setupContext.Database.UseTransactionAsync(transaction);

            setupContext.Users.Add(user);
            setupContext.Roles.Add(role);

            await setupContext.SaveChangesAsync();
        }

        // Act: Remove the role using the application handler
        await using (var removeContext = new IdentityDbContext(options))
        {
            await removeContext.Database.UseTransactionAsync(transaction);

            var handler = new RemoveRoleFromUserHandler(
                new UserRepository(removeContext),
                new RoleRepository(removeContext),
                new EfUnitOfWork(removeContext));

            await handler.HandleAsync(user.Id, role.Id);
        }

        // Assert: Verify the assignment was deleted
        await using (var verifyContext = new IdentityDbContext(options))
        {
            await verifyContext.Database.UseTransactionAsync(transaction);

            var loadedUser = await verifyContext.Users
                .AsNoTracking()
                .Include(u => u.Roles)
                .SingleAsync(u => u.Id == user.Id);

            Assert.False(loadedUser.HasRole(role.Id));
            Assert.Empty(loadedUser.Roles);

            var loadedRole = await verifyContext.Roles
                .AsNoTracking()
                .SingleAsync(r => r.Id == role.Id);

            Assert.Equal(role.Id, loadedRole.Id);
        }

        await transaction.RollbackAsync();
    }
}
