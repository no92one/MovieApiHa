namespace MovieApi.DTOs;

public record LoginResponseDto(
    string Message,
    UserResponseDto User
);
