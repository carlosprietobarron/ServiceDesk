
using ServiceDesk.Identity.Infrastructure;
using ServiceDesk.Identity.Application.Features.Users.CreateUser;
using ServiceDesk.Identity.Application.Features.Users.AssignRoleToUser;
using ServiceDesk.Identity.Application.Features.Users.RemoveRoleFromUser;
using ServiceDesk.Identity.Application.Features.Users.GetUserById;
using ServiceDesk.Identity.Application.Features.Users.GetUserRoles;
using ServiceDesk.Identity.Application.Features.Roles.CreateRole;
using ServiceDesk.Identity.Api.Endpoints;


var builder = WebApplication.CreateBuilder(args);

// Register Infrastructure dependencies
builder.Services.AddInfrastructure(builder.Configuration);


// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddScoped<AssignRoleToUserHandler>();
builder.Services.AddScoped<RemoveRoleFromUserHandler>();
builder.Services.AddScoped<CreateUserHandler>();
builder.Services.AddScoped<GetUserByIdHandler>();
builder.Services.AddScoped<GetUserRolesHandler>();
builder.Services.AddScoped<CreateRoleHandler>();


var app = builder.Build();
// Register Identity Service endpoints
app.MapUserEndpoints();
app.MapRoleEndpoints();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast =  Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}

public partial class Program { }
