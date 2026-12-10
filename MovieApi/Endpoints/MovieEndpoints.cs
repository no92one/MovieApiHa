using MovieApi.Models;
using MovieApi.DTOs;
using MovieApi.Repositories;

namespace MovieApi.Endpoints;

public static class MovieEndpoints
{
    public static void MapMovieEndpoints(this WebApplication app)
    {
        var movies = app.MapGroup("/api/movies")
            .WithTags("Movies");

        movies.MapGet("", GetAllMovies)
            .WithName("GetMovies")
            .WithSummary("Get all movies")
            .Produces<List<Movie>>(StatusCodes.Status200OK);

        movies.MapGet("/{id}", GetMovieByIdAsync)
            .WithName("GetMovieById")
            .WithSummary("Get a movie by ID")
            .Produces<Movie>(StatusCodes.Status200OK)
            .Produces<MessageResponseDto>(StatusCodes.Status400BadRequest)
            .Produces<MessageResponseDto>(StatusCodes.Status404NotFound);

        movies.MapPost("", async (
            CreateMovieDto data,
            IMovieRepository repository) =>
        {
            if (string.IsNullOrWhiteSpace(data.Title) ||
                string.IsNullOrWhiteSpace(data.Director) ||
                data.ReleaseYear < 1888)
            {
                return Results.BadRequest(new MessageResponseDto(
                    "Invalid movie data."
                ));
            }

            Movie movie = await repository.CreateMovieAsync(data);

            return Results.Created(
                $"/api/movies/{movie.Id}",
                movie
            );
        })
            .WithName("CreateMovie")
            .WithSummary("Create a movie")
            .Accepts<CreateMovieDto>("application/json")
            .Produces<Movie>(StatusCodes.Status201Created)
            .Produces<MessageResponseDto>(StatusCodes.Status400BadRequest);

        movies.MapDelete("/{id}", async (
            string id,
            IMovieRepository repository) =>
        {
            if (!int.TryParse(id, out int movieId) || movieId <= 0)
            {
                return Results.BadRequest(new MessageResponseDto(
                    "Invalid movie ID."
                ));
            }

            bool deleted = await repository.DeleteMovieAsync(movieId);

            if (!deleted)
            {
                return Results.NotFound(new MessageResponseDto(
                    "Movie not found."
                ));
            }

            return Results.NoContent();
        })
            .WithName("DeleteMovie")
            .WithSummary("Delete a movie")
            .Produces(StatusCodes.Status204NoContent)
            .Produces<MessageResponseDto>(StatusCodes.Status400BadRequest)
            .Produces<MessageResponseDto>(StatusCodes.Status404NotFound);

        movies.MapPut("/{id}", async (
            int id,
            UpdateMovieDto data,
            IMovieRepository repository) =>
        {
            if (id <= 0 ||
                string.IsNullOrWhiteSpace(data.Title) ||
                string.IsNullOrWhiteSpace(data.Director) ||
                data.ReleaseYear < 1888)
            {
                return Results.BadRequest(new MessageResponseDto(
                    "Invalid movie data."
                ));
            }

            Movie? movie = await repository.UpdateMovieAsync(id, data);

            if (movie is null)
            {
                return Results.NotFound();
            }

            return Results.Ok(movie);
        })
            .WithName("UpdateMovie")
            .WithSummary("Replace a movie")
            .Accepts<UpdateMovieDto>("application/json")
            .Produces<Movie>(StatusCodes.Status200OK)
            .Produces<MessageResponseDto>(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status404NotFound);

        movies.MapPatch("/{id}", async (
            int id,
            PatchMovieDto data,
            IMovieRepository repository) =>
        {
            if (id <= 0 ||
                (data.Title is not null &&
                 string.IsNullOrWhiteSpace(data.Title)) ||
                (data.Director is not null &&
                 string.IsNullOrWhiteSpace(data.Director)) ||
                (data.ReleaseYear is not null &&
                 data.ReleaseYear < 1888))
            {
                return Results.BadRequest(new MessageResponseDto(
                    "Invalid movie data."
                ));
            }

            Movie? movie = await repository.PatchMovieAsync(id, data);

            if (movie is null)
            {
                return Results.NotFound();
            }

            return Results.Ok(movie);
        })
            .WithName("PatchMovie")
            .WithSummary("Partially update a movie")
            .Accepts<PatchMovieDto>("application/json")
            .Produces<Movie>(StatusCodes.Status200OK)
            .Produces<MessageResponseDto>(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status404NotFound);

    }

    public static async Task<IResult> GetAllMovies(IMovieRepository repository)
    {
        List<Movie> result =
            await repository.GetMoviesAsync();

        return Results.Ok(result);
    }

    public static async Task<IResult> GetMovieByIdAsync(
        int id,
        IMovieRepository repository)
    {
        if (id <= 0)
        {
            return Results.BadRequest(new MessageResponseDto(
                "ID must be greater than zero."
            ));
        }

        Movie? movie = await repository.GetMovieAsync(id);

        if (movie is null)
        {
            return Results.NotFound(new MessageResponseDto(
                "Movie not found."
            ));
        }

        return Results.Ok(movie);
    }
}
