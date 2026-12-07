
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ServiceDesk.Identity.Application.Abstractions;
using ServiceDesk.Identity.Infrastructure.Persistence;
using ServiceDesk.Identity.Infrastructure.Persistence.UnitOfWork;
using ServiceDesk.Identity.Infrastructure.Persistence.Repositories;

namespace ServiceDesk.Identity.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString =
            configuration.GetConnectionString("Identity");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Falta configurar ConnectionStrings:Identity.");
        }

        services.AddDbContext<IdentityDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddScoped<IUserRepository, UserRepository>();

        services.AddScoped<IUnitOfWork, EfUnitOfWork>();

        services.AddScoped<IRoleRepository, RoleRepository>();

        return services;
    }
}
