
namespace ServiceDesk.Identity.Api.Contracts.Users;

public sealed record UserResponse(
    Guid Id,
    string CorporateEmail,
    string DisplayName,
    bool IsActive);
