# User Management API

This project is a simple User Management API built with ASP.NET Core. The API includes endpoints for managing users and middleware for handling common concerns like error handling, token validation, and logging. This README documents the changes made to the project with the help of GitHub Copilot and how it assisted in improving the codebase.

---

## Features Added with Copilot's Assistance

### 1. **Middleware for Unhandled Exceptions**
- **What was added**: Middleware to catch unhandled exceptions and return consistent error responses in JSON format.
- **How Copilot helped**: 
  - Suggested a try-catch block to wrap the middleware pipeline.
  - Provided a consistent JSON error response format: `{ "error": "Internal server error." }`.
  - Example:
    ```csharp
    app.Use(async (context, next) =>
    {
        try
        {
            await next();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unhandled exception: {ex.Message}");
            context.Response.StatusCode = 500;
            context.Response.ContentType = "application/json";
            var errorResponse = new { error = "Internal server error." };
            await context.Response.WriteAsJsonAsync(errorResponse);
        }
    });
    ```

---

### 2. **Middleware for Token Validation**
- **What was added**: Middleware to validate tokens from incoming requests, allowing access only to users with valid tokens, and returning a `401 Unauthorized` response for invalid or missing tokens.
- **How Copilot helped**:
  - Suggested checking the `Authorization` header for a token.
  - Provided a placeholder `IsValidToken` function for token validation.
  - Example:
    ```csharp
    app.Use(async (context, next) =>
    {
        if (!context.Request.Headers.TryGetValue("Authorization", out var token) || string.IsNullOrWhiteSpace(token))
        {
            context.Response.StatusCode = 401;
            await context.Response.WriteAsJsonAsync(new { error = "Unauthorized: Missing or invalid token." });
            return;
        }

        if (!IsValidToken(token))
        {
            context.Response.StatusCode = 401;
            await context.Response.WriteAsJsonAsync(new { error = "Unauthorized: Invalid token." });
            return;
        }

        await next();
    });

    bool IsValidToken(string token)
    {
        return token == "valid-token";
    }
    ```

---

### 3. **Middleware for Logging HTTP Requests and Responses**
- **What was added**: Middleware to log the HTTP method, request path, and response status code for every request.
- **How Copilot helped**:
  - Suggested using `Console.WriteLine` to log request and response details.
  - Example:
    ```csharp
    app.Use(async (context, next) =>
    {
        Console.WriteLine($"Request: {context.Request.Method} {context.Request.Path}");
        await next();
        Console.WriteLine($"Response: {context.Response.StatusCode}");
    });
    ```

---

### 4. **Validation for User Input Fields**
- **What was added**: Validation for `Name` and `Email` fields in the `POST` and `PUT` endpoints.
- **How Copilot helped**:
  - Suggested checking for empty or invalid fields.
  - Provided an email validation function using `System.Net.Mail.MailAddress`.
  - Example:
    ```csharp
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
    ```

---

### 5. **Error Handling for Failed Database Lookups**
- **What was added**: Improved error handling for `GET` and `DELETE` endpoints to return `404 Not Found` when a user is not found.
- **How Copilot helped**:
  - Suggested checking if the user exists before proceeding.
  - Provided consistent error messages for `404 Not Found`.
  - Example:
    ```csharp
    app.MapGet("/users/{id}", (int id) =>
    {
        var user = users.FirstOrDefault(u => u.Id == id);
        return user is not null
            ? Results.Ok(user)
            : Results.NotFound("User not found.");
    });

    app.MapDelete("/users/{id}", (int id) =>
    {
        var user = users.FirstOrDefault(u => u.Id == id);
        if (user is null)
            return Results.NotFound("User not found.");

        users.Remove(user);
        return Results.NoContent();
    });
    ```

---

### 6. **Performance Optimization for `GET /users` Endpoint**
- **What was added**: Pagination for the `GET /users` endpoint to handle large datasets efficiently.
- **How Copilot helped**:
  - Suggested using `Skip` and `Take` for pagination.
  - Provided default values for `page` and `pageSize` parameters.
  - Example:
    ```csharp
    app.MapGet("/users", (int? page, int? pageSize) =>
    {
        const int defaultPageSize = 10;
        page ??= 1;
        pageSize ??= defaultPageSize;

        var pagedUsers = users
            .Skip((page.Value - 1) * pageSize.Value)
            .Take(pageSize.Value)
            .ToList();

        return Results.Ok(pagedUsers);
    });
    ```

---

### 7. **Testing with HTTP File**
- **What was added**: A [UserManagementAPI.http](http://_vscodecontentref_/0) file to test the middleware and endpoints.
- **How Copilot helped**:
  - Suggested adding requests for valid/invalid tokens, missing tokens, and triggering exceptions.
  - Example:
    ```http
    ### Test Valid Token
    GET http://localhost:5156/users
    Authorization: valid-token

    ### Test Invalid Token
    GET http://localhost:5156/users
    Authorization: invalid-token

    ### Test Missing Token
    GET http://localhost:5156/users

    ### Test Unhandled Exception
    GET http://localhost:5156/throw
    Authorization: valid-token
    ```

---

## Summary of Copilot's Contributions
GitHub Copilot assisted in:
1. Writing middleware for error handling, token validation, and logging.
2. Adding validation for user input fields.
3. Improving error handling for database lookups.
4. Optimizing the `GET /users` endpoint with pagination.
5. Creating test cases in the `.http` file for thorough testing.

These contributions significantly improved the robustness, security, and maintainability of the API.

---

## How to Run
1. Start the API:
   ```bash
   dotnet run