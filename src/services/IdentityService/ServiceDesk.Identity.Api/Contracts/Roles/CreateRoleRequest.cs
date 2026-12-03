namespace ServiceDesk.Identity.Api.Contracts.Roles;

public sealed record CreateRoleRequest(
    string Name,
    string Description);
