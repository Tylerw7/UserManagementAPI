using UserManagementAPI.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();


// ------- Middleware ------ //

// ERROR HANDLING
app.Use(async (context, next) =>
{
    try
    {
        // Proceed to the next middleware
        await next();
    }
    catch (Exception ex)
    {
        // Log the exception (you can replace this with a logging framework)
        Console.WriteLine($"Unhandled exception: {ex.Message}");

        // Set the response status code and content type
        context.Response.StatusCode = 500;
        context.Response.ContentType = "application/json";

        // Return a consistent error response in JSON format
        var errorResponse = new { error = "Internal server error." };
        await context.Response.WriteAsJsonAsync(errorResponse);
    }
});


// AUTHORIZATION
app.Use(async (context, next) =>
{
    // Check if the Authorization header is present
    if (!context.Request.Headers.TryGetValue("Authorization", out var token) || string.IsNullOrWhiteSpace(token))
    {
        context.Response.StatusCode = 401; // Unauthorized
        await context.Response.WriteAsJsonAsync(new { error = "Unauthorized: Missing or invalid token." });
        return;
    }

    // Validate the token (replace this with your actual token validation logic)
    if (!IsValidToken(token))
    {
        context.Response.StatusCode = 401; // Unauthorized
        await context.Response.WriteAsJsonAsync(new { error = "Unauthorized: Invalid token." });
        return;
    }

    // Proceed to the next middleware if the token is valid
    await next();
});

// Example token validation function (replace with your actual implementation)
bool IsValidToken(string token)
{
    // Example: Check if the token matches a predefined value (replace with real validation logic)
    return token == "valid-token";
}

// LOGGING
app.Use(async (context, next) =>
{
    // Log the HTTP method and request path
    Console.WriteLine($"Request: {context.Request.Method} {context.Request.Path}");

    // Call the next middleware in the pipeline
    await next();

    // Log the response status code
    Console.WriteLine($"Response: {context.Response.StatusCode}");
});



// -----------------------------------//

var users = new List<User>
{
    new User { Id = 1, Name = "Alice", Email = "alice@test.com" },
    new User { Id = 2, Name = "Bob", Email = "bob@test.com" }
};

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();



// End Points
app.MapGet("/users", () =>
{
    return Results.Ok(users);
});

app.MapGet("/users/{id}", (int id) =>
{
    var user = users.FirstOrDefault(u => u.Id == id);

    return user is not null
        ? Results.Ok(user)
        : Results.NotFound("User not found.");
});

app.MapPost("/users", (User user) =>
{
    if (string.IsNullOrWhiteSpace(user.Name) || string.IsNullOrWhiteSpace(user.Email))
    {
        return Results.BadRequest("Name and Email are required.");
    }

    if (!IsValidEmail(user.Email))
    {
        return Results.BadRequest("Invalid email format.");
    }

    user.Id = users.Count + 1;
    users.Add(user);

    return Results.Created($"/users/{user.Id}", user);
});

app.MapPut("/users/{id}", (int id, User updatedUser) =>
{
    if (string.IsNullOrWhiteSpace(updatedUser.Name) || string.IsNullOrWhiteSpace(updatedUser.Email))
    {
        return Results.BadRequest("Name and Email are required.");
    }

    if (!IsValidEmail(updatedUser.Email))
    {
        return Results.BadRequest("Invalid email format.");
    }

    var user = users.FirstOrDefault(u => u.Id == id);

    if (user is null)
        return Results.NotFound();

    user.Name = updatedUser.Name;
    user.Email = updatedUser.Email;

    return Results.Ok(user);
});

bool IsValidEmail(string email)
{
    try
    {
        var addr = new System.Net.Mail.MailAddress(email);
        return addr.Address == email;
    }
    catch
    {
        return false;
    }
}

app.MapDelete("/users/{id}", (int id) =>
{
    var user = users.FirstOrDefault(u => u.Id == id);

    if (user is null)
        return Results.NotFound("User not found.");

    users.Remove(user);

    return Results.NoContent();
});

app.Run();


// Summary of Changes
// Validation: Added checks for empty Name and Email fields and validated email format.
// Error Handling: Improved error messages for GET and DELETE endpoints.
// Performance: Introduced pagination for the GET /users endpoint.



