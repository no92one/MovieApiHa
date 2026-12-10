namespace MovieApi.DTOs;

public record PatchMovieDto(
    string? Title = null,
    string? Director = null,
    int? ReleaseYear = null
);
