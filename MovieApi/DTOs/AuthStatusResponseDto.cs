namespace MovieApi.DTOs;

public record AuthStatusResponseDto(
    bool Authenticated,
    UserResponseDto User
);
