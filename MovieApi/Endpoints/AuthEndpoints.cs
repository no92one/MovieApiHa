using Microsoft.AspNetCore.Identity;
using MovieApi.DTOs;
using MovieApi.Models;
using MovieApi.Repositories;

namespace MovieApi.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this WebApplication app)
    {
        var auth = app.MapGroup("/api/auth")
            .WithTags("Auth");

        auth.MapPost("/login", async (
            LoginDto data,
            UserRepository repository,
            IPasswordHasher<User> passwordHasher,
            HttpContext context) =>
        {
            if (string.IsNullOrWhiteSpace(data.Username) ||
                string.IsNullOrWhiteSpace(data.Password))
            {
                return Results.BadRequest(new MessageResponseDto(
                    "Username and password are required."
                ));
            }

            User? user = await repository.GetUserByUsernameAsync(
                data.Username
            );

            if (user is null)
            {
                return Results.Unauthorized();
            }

            PasswordVerificationResult result =
                passwordHasher.VerifyHashedPassword(
                    user,
                    user.PasswordHash,
                    data.Password
                );

            if (result == PasswordVerificationResult.Failed)
            {
                return Results.Unauthorized();
            }

            // Skapa inloggad session
            await context.Session.LoadAsync();

            context.Session.SetInt32("UserId", user.Id);

            await context.Session.CommitAsync();

            return Results.Ok(new LoginResponseDto(
                "Login successful.",
                new UserResponseDto(
                    user.Id,
                    user.Username
                )
            ));
        })
            .WithName("Login")
            .WithSummary("Log in")
            .WithDescription("Verifies the credentials and starts a session. The session is kept in the MovieApi.Session cookie.")
            .Accepts<LoginDto>("application/json")
            .Produces<LoginResponseDto>(StatusCodes.Status200OK)
            .Produces<MessageResponseDto>(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status401Unauthorized);
        
        auth.MapGet("/login", async (
            HttpContext context,
            UserRepository repository) =>
        {
            await context.Session.LoadAsync();

            int? userId = context.Session.GetInt32("UserId");

            if (userId is null)
            {
                return Results.Unauthorized();
            }

            User? user = await repository.GetUserByIdAsync(
                userId.Value
            );

            if (user is null)
            {
                context.Session.Clear();
                await context.Session.CommitAsync();

                return Results.Unauthorized();
            }

            return Results.Ok(new AuthStatusResponseDto(
                true,
                new UserResponseDto(
                    user.Id,
                    user.Username
                )
            ));
        })
            .WithName("GetLoginStatus")
            .WithSummary("Get the logged-in user")
            .Produces<AuthStatusResponseDto>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status401Unauthorized);
        
        auth.MapDelete("/login", async (HttpContext context) =>
        {
            await context.Session.LoadAsync();

            context.Session.Clear();

            await context.Session.CommitAsync();

            return Results.NoContent();
        })
            .WithName("Logout")
            .WithSummary("Log out")
            .Produces(StatusCodes.Status204NoContent);
    }
}