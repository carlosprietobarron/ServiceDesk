
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Npgsql;
using ServiceDesk.Identity.Domain.Roles;
using ServiceDesk.Identity.Infrastructure.Persistence;
using ServiceDesk.Identity.Infrastructure.Persistence.Repositories;
using ServiceDesk.Identity.Infrastructure.Persistence.UnitOfWork;

namespace ServiceDesk.Identity.IntegrationTests;

public sealed class RolePersistenceTests
{
    [Fact]
    public async Task SavesAndLoadsRole()
    {
        // Arrange: Load Identity connection string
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

        var roleName = $"TestRole-{Guid.NewGuid():N}";
        Guid roleId;

        // Act: Save role
        await using (var writeContext = new IdentityDbContext(options))
        {
            await writeContext.Database.UseTransactionAsync(transaction);

            var repository = new RoleRepository(writeContext);
            var unitOfWork = new EfUnitOfWork(writeContext);

            var role = new Role(
                roleName,
                "Integration test role");

            roleId = role.Id;

            await repository.AddAsync(role);
            await unitOfWork.SaveChangesAsync();
        }

        // Assert: Read role with a different DbContext
        await using (var readContext = new IdentityDbContext(options))
        {
            await readContext.Database.UseTransactionAsync(transaction);

            var repository = new RoleRepository(readContext);

            var loaded = await repository.GetByIdAsync(roleId);

            Assert.NotNull(loaded);
            Assert.Equal(roleName, loaded.Name);
            Assert.Equal("Integration test role", loaded.Description);

            var loadedByName =
                await repository.GetByNameAsync(roleName);

            Assert.NotNull(loadedByName);
            Assert.Equal(roleId, loadedByName.Id);
        }

        // Cleanup: Roll back test transaction
        await transaction.RollbackAsync();
    }
}
