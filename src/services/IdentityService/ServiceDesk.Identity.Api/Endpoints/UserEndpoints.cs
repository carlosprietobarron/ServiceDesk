
using ServiceDesk.Identity.Api.Contracts.Users;
using ServiceDesk.Identity.Application.Features.Users.CreateUser;
using ServiceDesk.Identity.Application.Features.Users.GetUserById;
using ServiceDesk.Identity.Application.Features.Users.GetUserRoles;

namespace ServiceDesk.Identity.Api.Endpoints;

public static class UserEndpoints
{
    public static IEndpointRouteBuilder MapUserEndpoints(
        this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/users")
            .WithTags("Users");

        group.MapPost("/", async (
            CreateUserRequest request,
            CreateUserHandler handler,
            CancellationToken cancellationToken) =>
        {
            if (string.IsNullOrWhiteSpace(request.CorporateEmail) ||
                string.IsNullOrWhiteSpace(request.DisplayName))
            {
                return Results.BadRequest(
                    new { Error = "Email and display name are required." });
            }

            try
            {
                var user = await handler.HandleAsync(
                    request.CorporateEmail,
                    request.DisplayName,
                    cancellationToken);

                var response = new UserResponse(
                    user.Id,
                    user.CorporateEmail,
                    user.DisplayName,
                    user.IsActive);

                return Results.Created(
                    $"/api/users/{user.Id}",
                    response);
            }
            catch (InvalidOperationException)
            {
                return Results.Conflict(
                    new { Error = "A user with this email already exists." });
            }
        })
        .WithName("CreateUser");


        group.MapGet("/{id:guid}", async (
            Guid id,
            GetUserByIdHandler handler,
            CancellationToken cancellationToken) =>
        {
            if (id == Guid.Empty)
            {
                return Results.BadRequest(
                    new { Error = "User ID cannot be empty." });
            }

            var user = await handler.HandleAsync(
                id,
                cancellationToken);

            if (user is null)
            {
                return Results.NotFound(
                    new { Error = "User not found." });
            }

            var response = new UserResponse(
                user.Id,
                user.CorporateEmail,
                user.DisplayName,
                user.IsActive);

            return Results.Ok(response);
        })
        .WithName("GetUserById");


        group.MapGet("/{id:guid}/roles", async (
            Guid id,
            GetUserRolesHandler handler,
            CancellationToken cancellationToken) =>
        {
            if (id == Guid.Empty)
            {
                return Results.BadRequest(
                    new { Error = "User ID cannot be empty." });
            }

            var roleIds = await handler.HandleAsync(
                id,
                cancellationToken);

            if (roleIds is null)
            {
                return Results.NotFound(
                    new { Error = "User not found." });
            }

            return Results.Ok(roleIds);
        })
        .WithName("GetUserRoles");


        return app;
    }
}
