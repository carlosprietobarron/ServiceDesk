using ServiceDesk.Identity.Api.Contracts.Roles;
using ServiceDesk.Identity.Application.Features.Roles.CreateRole;

namespace ServiceDesk.Identity.Api.Endpoints;

public static class RoleEndpoints
{
    public static IEndpointRouteBuilder MapRoleEndpoints(
        this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/roles")
            .WithTags("Roles");

        group.MapPost("/", async (
            CreateRoleRequest request,
            CreateRoleHandler handler,
            CancellationToken cancellationToken) =>
        {
            if (string.IsNullOrWhiteSpace(request.Name) ||
                string.IsNullOrWhiteSpace(request.Description))
            {
                return Results.BadRequest(
                    new { Error = "Role name and description are required." });
            }

            try
            {
                var role = await handler.HandleAsync(
                    request.Name,
                    request.Description,
                    cancellationToken);

                var response = new RoleResponse(
                    role.Id,
                    role.Name,
                    role.Description);

                return Results.Created(
                    $"/api/roles/{role.Id}",
                    response);
            }
            catch (InvalidOperationException)
            {
                return Results.Conflict(
                    new { Error = "A role with this name already exists." });
            }
        })
        .WithName("CreateRole");

        return app;
    }
}
