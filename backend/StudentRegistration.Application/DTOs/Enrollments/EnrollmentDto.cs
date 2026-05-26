using StudentRegistration.Application.DTOs.Subjects;

namespace StudentRegistration.Application.DTOs.Enrollments;

public record EnrollmentDto(int Id, SubjectDto Subject, int TotalCredits);
