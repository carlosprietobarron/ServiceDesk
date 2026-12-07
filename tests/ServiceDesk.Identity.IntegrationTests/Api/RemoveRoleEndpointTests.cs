
using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using ServiceDesk.Identity.Application.Abstractions;

namespace ServiceDesk.Identity.IntegrationTests.Api;

public sealed class RemoveRoleEndpointTests
{
    [Fact]
    public async Task RemoveRole_ShouldReturnNoContent()
    {
        // Arrange
        await using var factory = new IdentityApiFactory();
        using var client = factory.CreateClient();

        using var scope = factory.Services.CreateScope();

        var userRepository = scope.ServiceProvider
            .GetRequiredService<IUserRepository>();

        var user = await userRepository.GetByEmailAsync(
            "test@empresa.com");

        Assert.NotNull(user);

        // Crear el rol
        var createResponse = await client.PostAsJsonAsync(
            "/api/roles",
            new
            {
                Name = "Administrator",
                Description = "System administrator"
            });

        Assert.Equal(
            HttpStatusCode.Created,
            createResponse.StatusCode);

        var role = await createResponse.Content
            .ReadFromJsonAsync<RoleResponse>();

        Assert.NotNull(role);

        // Asignar el rol al usuario
        var assignResponse = await client.PostAsJsonAsync(
            $"/api/users/{user.Id}/roles",
            new { RoleId = role.Id });

        Assert.Equal(
            HttpStatusCode.NoContent,
            assignResponse.StatusCode);

        // Act: retirar el rol
        var response = await client.DeleteAsync(
            $"/api/users/{user.Id}/roles/{role.Id}");

        // Assert
        Assert.Equal(
            HttpStatusCode.NoContent,
            response.StatusCode);

        // Verificar que el usuario ya no tiene roles
        var assignedRoles = await client.GetFromJsonAsync<Guid[]>(
            $"/api/users/{user.Id}/roles");

        Assert.NotNull(assignedRoles);
        Assert.Empty(assignedRoles);
    }


    [Fact]
    public async Task RemoveRole_ShouldReturnConflict_WhenRoleIsNotAssigned()
    {
        // Arrange
        await using var factory = new IdentityApiFactory();
        using var client = factory.CreateClient();

        using var scope = factory.Services.CreateScope();

        var userRepository = scope.ServiceProvider
            .GetRequiredService<IUserRepository>();

        var user = await userRepository.GetByEmailAsync(
            "test@empresa.com");

        Assert.NotNull(user);

        // Crear un rol válido
        var createResponse = await client.PostAsJsonAsync(
            "/api/roles",
            new
            {
                Name = "Administrator",
                Description = "System administrator"
            });

        Assert.Equal(
            HttpStatusCode.Created,
            createResponse.StatusCode);

        var role = await createResponse.Content
            .ReadFromJsonAsync<RoleResponse>();

        Assert.NotNull(role);

        // El rol existe, pero no está asignado al usuario.

        // Act
        var response = await client.DeleteAsync(
            $"/api/users/{user.Id}/roles/{role.Id}");

        // Assert
        Assert.Equal(
            HttpStatusCode.Conflict,
            response.StatusCode);

        var responseBody = await response.Content.ReadAsStringAsync();

        Assert.Contains(
            "The user does not have this role.",
            responseBody);
    }


    [Fact]
    public async Task RemoveRole_ShouldReturnNotFound_WhenUserDoesNotExist()
    {
        // Arrange
        await using var factory = new IdentityApiFactory();
        using var client = factory.CreateClient();

        // Crear un rol válido
        var createResponse = await client.PostAsJsonAsync(
            "/api/roles",
            new
            {
                Name = "Administrator",
                Description = "System administrator"
            });

        Assert.Equal(
            HttpStatusCode.Created,
            createResponse.StatusCode);

        var role = await createResponse.Content
            .ReadFromJsonAsync<RoleResponse>();

        Assert.NotNull(role);

        var nonexistentUserId = Guid.NewGuid();

        // Act
        var response = await client.DeleteAsync(
            $"/api/users/{nonexistentUserId}/roles/{role.Id}");

        // Assert
        Assert.Equal(
            HttpStatusCode.NotFound,
            response.StatusCode);

        var responseBody = await response.Content.ReadAsStringAsync();

        Assert.Contains("User not found.", responseBody);
    }


    [Fact]
    public async Task RemoveRole_ShouldReturnNotFound_WhenRoleDoesNotExist()
    {
        // Arrange
        await using var factory = new IdentityApiFactory();
        using var client = factory.CreateClient();

        using var scope = factory.Services.CreateScope();

        var userRepository = scope.ServiceProvider
            .GetRequiredService<IUserRepository>();

        var user = await userRepository.GetByEmailAsync(
            "test@empresa.com");

        Assert.NotNull(user);

        var nonexistentRoleId = Guid.NewGuid();

        // Act
        var response = await client.DeleteAsync(
            $"/api/users/{user.Id}/roles/{nonexistentRoleId}");

        // Assert
        Assert.Equal(
            HttpStatusCode.NotFound,
            response.StatusCode);

        var responseBody = await response.Content.ReadAsStringAsync();

        Assert.Contains("Role not found.", responseBody);
    }

    private sealed record RoleResponse(
        Guid Id,
        string Name,
        string Description);
}
