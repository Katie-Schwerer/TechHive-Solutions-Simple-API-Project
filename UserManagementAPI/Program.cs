
using UserManagementAPI.Models;
using UserManagementAPI;
using Microsoft.AspNetCore.Builder;
using System.Text.RegularExpressions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "Enter 'Bearer' [space] and then your token in the text input below. Example: 'Bearer mysecrettoken'"
    });
    options.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

var users = new Dictionary<int, User>();
var nextId = 1;


// GET all users
app.MapGet("/api/users", () => Results.Ok(users.Values));


// GET user by ID
app.MapGet("/api/users/{id}", (int id) =>
{
    try
    {
        if (users.TryGetValue(id, out var user))
            return Results.Ok(user);
        return Results.NotFound();
    }
    catch (Exception ex)
    {
        return Results.Problem(ex.Message);
    }
});


// POST create user



app.MapPost("/api/users", (User user) =>
{
    try
    {
        if (string.IsNullOrWhiteSpace(user.Name))
            return Results.BadRequest("Name is required.");

        var emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
        if (string.IsNullOrWhiteSpace(user.Email) || !Regex.IsMatch(user.Email, emailPattern))
            return Results.BadRequest("A valid email is required.");

        user.Id = nextId++;
        users[user.Id] = user;
        return Results.Created($"/api/users/{user.Id}", user);
    }
    catch (Exception ex)
    {
        return Results.Problem(ex.Message);
    }
});


// PUT update user
app.MapPut("/api/users/{id}", (int id, User updatedUser) =>
{
    try
    {
        if (!users.TryGetValue(id, out var user))
            return Results.NotFound();
        if (string.IsNullOrWhiteSpace(updatedUser.Name))
            return Results.BadRequest("Name is required.");
        if (string.IsNullOrWhiteSpace(updatedUser.Email) || !updatedUser.Email.Contains("@"))
            return Results.BadRequest("A valid email is required.");

        user.Name = updatedUser.Name;
        user.Email = updatedUser.Email;
        users[id] = user;
        return Results.NoContent();
    }
    catch (Exception ex)
    {
        return Results.Problem(ex.Message);
    }
});


// DELETE user
app.MapDelete("/api/users/{id}", (int id) =>
{
    try
    {
        if (!users.Remove(id))
            return Results.NotFound();
        return Results.NoContent();
    }
    catch (Exception ex)
    {
        return Results.Problem(ex.Message);
    }
});





// 1. Error-handling middleware first
app.UseExceptionHandling();
// 2. Authentication (token validation) middleware next
app.UseTokenValidation();
// 3. Logging middleware last
app.UseRequestLogging();

app.Run();

