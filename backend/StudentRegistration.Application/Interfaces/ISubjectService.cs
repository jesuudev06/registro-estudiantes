using StudentRegistration.Application.DTOs.Subjects;

namespace StudentRegistration.Application.Interfaces;

public interface ISubjectService
{
    Task<List<SubjectDto>> GetAllAsync(string? search = null);
}
