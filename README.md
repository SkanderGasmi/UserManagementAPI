# User Management API

A learning project built with ASP.NET Core Web API and C#. It demonstrates CRUD operations, dependency injection, request validation, duplicate-email handling, and custom request-logging middleware.

## Requirements
- .NET 8 SDK
- Swagger UI, Postman, or curl

## Run the API
```bash
dotnet restore
dotnet build
dotnet run
```

The application prints its local addresses in the terminal. In the Development environment, open `/swagger` on the displayed address to explore the API.

## API endpoints

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/users` | Get all users |
| GET | `/api/users/{id}` | Get one user |
| POST | `/api/users` | Create a user |
| PUT | `/api/users/{id}` | Update a user |
| DELETE | `/api/users/{id}` | Delete a user |

Example JSON:
```json
{
  "name": "Jordan Lee",
  "email": "jordan@example.com",
  "age": 26
}
```

## Validation and responses
- Name is required and must contain 2–50 characters.
- Email is required and must be valid.
- Age must be between 18 and 100.
- Duplicate email addresses return HTTP 409 Conflict.
- Missing users return HTTP 404 Not Found.
- Successful creation returns HTTP 201 Created.
- Successful deletion returns HTTP 204 No Content.
- Invalid model data returns HTTP 400 Bad Request through ASP.NET Core model validation.

## Middleware
`RequestLoggingMiddleware` records the HTTP method, path, response status, and elapsed time. It is registered in `Program.cs`.

## Project structure
- `Controllers/`: API endpoints.
- `Models/`: data and validation models.
- `Services/`: user service abstraction and implementation.
- `Middleware/`: custom request logging.
- `Program.cs`: dependency injection and HTTP pipeline.

## Storage limitation
This assignment version uses in-memory storage. Sample users reset whenever the application restarts. A production application should use persistent storage, such as SQL Server or PostgreSQL with Entity Framework Core.

## Required Copilot debugging activity
The course rubric asks you to use GitHub Copilot to debug the code. Do not claim this activity is complete until you perform it.

1. Open the project in Visual Studio or VS Code with GitHub Copilot enabled.
2. Ask Copilot Chat: "Review UsersController.cs and InMemoryUserService.cs for bugs, edge cases, and incorrect HTTP behavior. Explain each issue before suggesting a fix."
3. Review the suggestions, apply only fixes you understand, and run `dotnet build`.
4. Test the CRUD routes and invalid-data cases.
5. Record one issue Copilot identified, the fix you accepted, and the test result.

## Manual test checklist
1. GET `/api/users` returns the sample users.
2. GET `/api/users/1` returns one user.
3. POST a valid JSON body creates a user.
4. POST the same email again returns 409.
5. PUT `/api/users/1` updates the user.
6. DELETE `/api/users/1` returns 204.
7. Send invalid email or age 12 and verify 400.

Educational project.
