namespace StudentRegistration.Application.DTOs.Students;

public record UpdateStudentDto(
    string FirstName,
    string? MiddleName,
    string LastName,
    string? SecondLastName,
    string? Phone
);
