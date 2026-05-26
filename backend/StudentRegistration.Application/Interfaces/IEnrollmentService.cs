using StudentRegistration.Application.DTOs.Enrollments;

namespace StudentRegistration.Application.Interfaces;

public interface IEnrollmentService
{
    Task<List<EnrollmentDto>> GetMyEnrollmentsAsync(int studentId);
    Task<EnrollmentDto> EnrollAsync(int studentId, CreateEnrollmentDto dto);
    Task UnenrollAsync(int studentId, int subjectId);
    Task<List<string>> GetClassmatesAsync(int studentId, int subjectId);
}
