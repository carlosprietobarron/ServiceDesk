
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using ServiceDesk.Identity.Application.Abstractions;
using ServiceDesk.Identity.Domain.Roles;
using ServiceDesk.Identity.Domain.Users;

namespace ServiceDesk.Identity.IntegrationTests.Api;

public sealed class IdentityApiFactory : WebApplicationFactory<Program>
{
    //public Guid TestUserId { get; } = Guid.NewGuid();

    private readonly FakeUserRepository _userRepository = new();
    public Guid TestUserId => _userRepository.User.Id;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((context, config) =>
        {
            config.AddInMemoryCollection(
                new Dictionary<string, string?>
                {
                    ["ConnectionStrings:Identity"] =
                        "Host=localhost;Database=unused_test;Username=unused;Password=unused"
                });
        });

        builder.ConfigureTestServices(services =>
        {
            // Quitar las implementaciones reales
            services.RemoveAll<IUserRepository>();
            services.RemoveAll<IRoleRepository>();
            services.RemoveAll<IUnitOfWork>();

            // Registrar nuestras implementaciones de prueba
            services.AddSingleton<IUserRepository>(_userRepository);
            services.AddSingleton<IRoleRepository, FakeRoleRepository>();
            services.AddSingleton<IUnitOfWork, FakeUnitOfWork>();
        });
    }


    private sealed class FakeUserRepository : IUserRepository
    {
        public User User { get; } =
            new("test@empresa.com", "Test User");

        public Task<User?> GetByIdAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult(
                User.Id == id ? User : null);
        }

        public Task<User?> GetByEmailAsync(
            string corporateEmail,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult(
                User.CorporateEmail == corporateEmail ? User : null);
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
        private readonly List<Role> _roles = new();

        public Task<Role?> GetByIdAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult(
                _roles.FirstOrDefault(role => role.Id == id));
        }

        public Task<Role?> GetByNameAsync(
            string name,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult(
                _roles.FirstOrDefault(role => role.Name == name));
        }

        public Task AddAsync(
            Role role,
            CancellationToken cancellationToken = default)
        {
            _roles.Add(role);
            return Task.CompletedTask;
        }
    }

    private sealed class FakeUnitOfWork : IUnitOfWork
    {
        public Task<int> SaveChangesAsync(
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult(1);
        }
    }
}
