
using UserManagementAPI.Models;
using System.Text.RegularExpressions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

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


app.Run();

