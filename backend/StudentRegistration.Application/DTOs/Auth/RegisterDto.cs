namespace StudentRegistration.Application.DTOs.Auth;

public record RegisterDto(
    string FirstName,
    string? MiddleName,
    string LastName,
    string? SecondLastName,
    string Email,
    string? Phone,
    int DocumentTypeId,
    string DocumentNumber,
    string Password
);
