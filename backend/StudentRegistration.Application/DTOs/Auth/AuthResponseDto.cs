namespace StudentRegistration.Application.DTOs.Auth;

public record AuthResponseDto(string Token, int StudentId, string FullName, string Email);
