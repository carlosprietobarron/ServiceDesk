
using System.Net;
using System.Net.Http.Json;

namespace ServiceDesk.Identity.IntegrationTests.Api;

public sealed class CreateRoleEndpointTests
{
    [Fact]
    public async Task CreateRole_ShouldReturnCreated()
    {
        // Arrange
        await using var factory = new IdentityApiFactory();
        using var client = factory.CreateClient();

        var request = new
        {
            Name = "Administrator",
            Description = "System administrator"
        };

        // Act
        var response = await client.PostAsJsonAsync(
            "/api/roles",
            request);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var role = await response.Content.ReadFromJsonAsync<RoleResponse>();

        Assert.NotNull(role);
        Assert.NotEqual(Guid.Empty, role.Id);
        Assert.Equal("Administrator", role.Name);
        Assert.Equal("System administrator", role.Description);
    }


    [Theory]
    [InlineData("", "System administrator")]
    [InlineData("Administrator", "")]
    [InlineData(" ", "System administrator")]
    public async Task CreateRole_ShouldReturnBadRequest(
        string name,
        string description)
    {
        // Arrange
        await using var factory = new IdentityApiFactory();
        using var client = factory.CreateClient();

        var request = new
        {
            Name = name,
            Description = description
        };

        // Act
        var response = await client.PostAsJsonAsync(
            "/api/roles",
            request);

        // Assert
        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode);
    }


    [Fact]
    public async Task CreateRole_ShouldReturnConflict_WhenNameExists()
    {
        // Arrange
        await using var factory = new IdentityApiFactory();
        using var client = factory.CreateClient();

        var request = new
        {
            Name = "Administrator",
            Description = "System administrator"
        };

        // Act
        var firstResponse = await client.PostAsJsonAsync(
            "/api/roles",
            request);

        var duplicateResponse = await client.PostAsJsonAsync(
            "/api/roles",
            request);

        // Assert
        Assert.Equal(
            HttpStatusCode.Created,
            firstResponse.StatusCode);

        Assert.Equal(
            HttpStatusCode.Conflict,
            duplicateResponse.StatusCode);
    }


    private sealed record RoleResponse(
        Guid Id,
        string Name,
        string Description);
}
