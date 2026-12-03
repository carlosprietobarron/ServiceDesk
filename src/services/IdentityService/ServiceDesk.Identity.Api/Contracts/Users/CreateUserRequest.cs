
namespace ServiceDesk.Identity.Api.Contracts.Users;

public sealed record CreateUserRequest(
    string CorporateEmail,
    string DisplayName);
