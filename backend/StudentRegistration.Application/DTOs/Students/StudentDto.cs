using StudentRegistration.Application.DTOs.Subjects;

namespace StudentRegistration.Application.DTOs.Students;

public record StudentDto(
    int Id,
    string FirstName,
    string? MiddleName,
    string LastName,
    string? SecondLastName,
    string Email,
    string? Phone,
    string DocumentType,
    string DocumentNumber,
    List<SubjectDto> EnrolledSubjects
);
