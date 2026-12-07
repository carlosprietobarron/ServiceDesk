
using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using ServiceDesk.Identity.Application.Abstractions;

namespace ServiceDesk.Identity.IntegrationTests.Api;

public sealed class AssignRoleEndpointTests
{
    [Fact]
    public async Task AssignRole_ShouldReturnNoContent()
    {
        // Arrange
        await using var factory = new IdentityApiFactory();
        using var client = factory.CreateClient();


        using var scope = factory.Services.CreateScope();

        var userRepository = scope.ServiceProvider
            .GetRequiredService<IUserRepository>();

        Assert.Contains(
            "FakeUserRepository",
            userRepository.GetType().Name);

        var testUser = await userRepository.GetByEmailAsync(
             "test@empresa.com");

        Assert.NotNull(testUser);

        var userId = testUser.Id;

        Assert.NotEqual(Guid.Empty, userId);


        // using var scope = factory.Services.CreateScope();

        var repository = scope.ServiceProvider
            .GetRequiredService<IRoleRepository>();

        Assert.Contains(
            "FakeRoleRepository",
            repository.GetType().Name);

        // Crear un rol mediante HTTP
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

        // Act
        var response = await client.PostAsJsonAsync(
            $"/api/users/{userId}/roles",
            new { RoleId = role.Id });

        // Assert no content
        var responseBody = await response.Content.ReadAsStringAsync();

        Assert.True(
            response.StatusCode == HttpStatusCode.NoContent,
            $"HTTP {(int)response.StatusCode}: {responseBody}");

        // Verificar mediante GET
        var assignedRoles = await client.GetFromJsonAsync<Guid[]>(
            $"/api/users/{userId}/roles");

        Assert.NotNull(assignedRoles);
        Assert.Contains(role.Id, assignedRoles);
    }



    [Fact]
    public async Task AssignRole_ShouldReturnConflict_WhenAlreadyAssigned()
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

        var createResponse = await client.PostAsJsonAsync(
            "/api/roles",
            new
            {
                Name = "Administrator",
                Description = "System administrator"
            });

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        var role = await createResponse.Content
            .ReadFromJsonAsync<RoleResponse>();

        Assert.NotNull(role);

        var url = $"/api/users/{user.Id}/roles";

        // Act
        var firstResponse = await client.PostAsJsonAsync(
            url,
            new { RoleId = role.Id });

        var duplicateResponse = await client.PostAsJsonAsync(
            url,
            new { RoleId = role.Id });

        // Assert
        Assert.Equal(
            HttpStatusCode.NoContent,
            firstResponse.StatusCode);

        Assert.Equal(
            HttpStatusCode.Conflict,
            duplicateResponse.StatusCode);
    }



    [Fact]
    public async Task AssignRole_ShouldReturnNotFound_WhenUserDoesNotExist()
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

        // Identificador de un usuario que no existe
        var nonexistentUserId = Guid.NewGuid();

        // Act
        var response = await client.PostAsJsonAsync(
            $"/api/users/{nonexistentUserId}/roles",
            new { RoleId = role.Id });

        // Assert
        Assert.Equal(
            HttpStatusCode.NotFound,
            response.StatusCode);

        var responseBody = await response.Content
            .ReadAsStringAsync();

        Assert.Contains("User not found.", responseBody);
    }


    [Fact]
    public async Task AssignRole_ShouldReturnNotFound_WhenRoleDoesNotExist()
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
        var response = await client.PostAsJsonAsync(
            $"/api/users/{user.Id}/roles",
            new { RoleId = nonexistentRoleId });

        // Assert
        Assert.Equal(
            HttpStatusCode.NotFound,
            response.StatusCode);

        var responseBody = await response.Content
            .ReadAsStringAsync();

        Assert.Contains("Role not found.", responseBody);
    }

    private sealed record RoleResponse(
        Guid Id,
        string Name,
        string Description);
}
