
using Microsoft.EntityFrameworkCore;
using ServiceDesk.Identity.Application.Abstractions;
using ServiceDesk.Identity.Domain.Users;
using ServiceDesk.Identity.Infrastructure.Persistence;

namespace ServiceDesk.Identity.Infrastructure.Persistence.Repositories;

public sealed class UserRepository : IUserRepository
{
    private readonly IdentityDbContext _dbContext;

    public UserRepository(IdentityDbContext dbContext)
    {
        ArgumentNullException.ThrowIfNull(dbContext);
        _dbContext = dbContext;
    }
    public async Task<User?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.Users
            .Include(user => user.Roles)
            .FirstOrDefaultAsync(
                user => user.Id == id,
                cancellationToken);
    }


    public async Task<User?> GetByEmailAsync(
        string corporateEmail,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.Users
            .FirstOrDefaultAsync(
                user => user.CorporateEmail == corporateEmail,
                cancellationToken);
    }

    public async Task AddAsync(
        User user,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(user);

        await _dbContext.Users.AddAsync(
            user,
            cancellationToken);
    }
}
