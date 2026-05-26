using StudentRegistration.Application.DTOs.Students;

namespace StudentRegistration.Application.Interfaces;

public interface IStudentService
{
    Task<List<StudentDto>> GetAllAsync();
    Task<List<StudentDto>> SearchAsync(string query);
    Task<StudentDto?> GetByIdAsync(int id);
    Task<StudentDto> UpdateAsync(int studentId, UpdateStudentDto dto);
    Task DeleteAsync(int studentId);
}
