namespace ServiceDesk.Identity.Api.Contracts.Roles;

public sealed record RoleResponse(
    Guid Id,
    string Name,
    string Description);
