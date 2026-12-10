using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Identity;
using MovieApi.Models;
using MovieApi.Repositories;
using MySqlConnector;
using MovieApi.Endpoints;

var builder = WebApplication.CreateBuilder(args);

// Siffror måste skickas som JSON-tal (inte strängar), så att specen säger "integer"
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.NumberHandling = JsonNumberHandling.Strict;
});

// OpenAPI-dokument (OpenAPI 3.1), serveras på /openapi/v1.json
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, context, cancellationToken) =>
    {
        document.Info.Title = "Movie API";
        document.Info.Version = "v1";
        document.Info.Description =
            "API for managing movies and users. Authentication uses a session cookie (MovieApi.Session) set by POST /api/auth/login.";
        return Task.CompletedTask;
    });
});

// Anslutningssträngen läses från konfigurationen: user secrets i Development,
// eller miljövariabeln ConnectionStrings__DefaultConnection (går före user secrets)
string connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "Connection string 'DefaultConnection' is not configured. " +
        "Set it with: dotnet user-secrets set \"ConnectionStrings:DefaultConnection\" \"<connection string>\" --project MovieApi");

// Repositories
builder.Services.AddScoped<IMovieRepository, MovieRepository>();
builder.Services.AddScoped<UserRepository>();

// Lösenordshashning
builder.Services.AddSingleton<
    IPasswordHasher<User>,
    PasswordHasher<User>>();

// Sessionslagring
builder.Services.AddDistributedMemoryCache();

// Sessionskonfiguration
builder.Services.AddSession(options =>
{
    options.Cookie.Name = "MovieApi.Session";
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;

    options.IdleTimeout = TimeSpan.FromMinutes(20);
});


var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    // OpenAPI-specen som JSON
    app.MapOpenApi();

    // Swagger UI på /swagger, läser specen ovan
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "Movie API v1");
    });
}

app.MapGet("/", () => "Hello World!")
    .ExcludeFromDescription();

app.MapGet("/test", () => "Jag är en annan endpoint, som ligger på /test")
    .ExcludeFromDescription();

app.MapGet("/api/health/db", async (ILogger<Program> logger) =>
{

    try
    {
        await using var connection =
            new MySqlConnection(connectionString);

        await connection.OpenAsync();

        await using var command =
            new MySqlCommand("SELECT 1;", connection);

        object? result = await command.ExecuteScalarAsync();

        return Results.Ok(new
        {
            message = "Database connection successful",
            result
        });
    }
    catch (MySqlException ex)
    {
        logger.LogError(ex, "Database connection failed");

        return Results.Problem(
            title: "Database unavailable",
            statusCode: 503
        );
    }
})
    .WithTags("Health")
    .WithName("CheckDatabaseHealth")
    .WithSummary("Check the database connection")
    .Produces(StatusCodes.Status200OK)
    .ProducesProblem(StatusCodes.Status503ServiceUnavailable);

// Middleware
app.UseRouting();
app.UseSession();

// Endpoints
app.MapMovieEndpoints();
app.MapUserEndpoints();
app.MapAuthEndpoints();

app.Run();
