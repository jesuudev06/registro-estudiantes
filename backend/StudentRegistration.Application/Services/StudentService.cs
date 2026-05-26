using Microsoft.EntityFrameworkCore;
using StudentRegistration.Application.DTOs.Students;
using StudentRegistration.Application.DTOs.Subjects;
using StudentRegistration.Application.Interfaces;
using StudentRegistration.Infrastructure.Data;

namespace StudentRegistration.Application.Services;

public class StudentService(AppDbContext db) : IStudentService
{
    public async Task<List<StudentDto>> GetAllAsync()
    {
        var students = await db.Students
            .Include(s => s.DocumentType)
            .Include(s => s.Enrollments).ThenInclude(e => e.Subject)
                .ThenInclude(s => s.ProfessorSubjects).ThenInclude(ps => ps.Professor)
            .ToListAsync();

        return students.Select(MapToDto).ToList();
    }

    public async Task<List<StudentDto>> SearchAsync(string query)
    {
        var students = await db.Students
            .FromSqlRaw(
                "SELECT * FROM students WHERE MATCH(first_name, middle_name, last_name, second_last_name) AGAINST({0} IN BOOLEAN MODE) OR document_number LIKE {1}",
                query + "*", $"%{query}%")
            .Include(s => s.DocumentType)
            .Include(s => s.Enrollments).ThenInclude(e => e.Subject)
                .ThenInclude(s => s.ProfessorSubjects).ThenInclude(ps => ps.Professor)
            .ToListAsync();

        return students.Select(MapToDto).ToList();
    }

    public async Task<StudentDto?> GetByIdAsync(int id)
    {
        var student = await db.Students
            .Include(s => s.DocumentType)
            .Include(s => s.Enrollments).ThenInclude(e => e.Subject)
                .ThenInclude(s => s.ProfessorSubjects).ThenInclude(ps => ps.Professor)
            .FirstOrDefaultAsync(s => s.Id == id);

        return student is null ? null : MapToDto(student);
    }

    public async Task<StudentDto> UpdateAsync(int studentId, UpdateStudentDto dto)
    {
        var student = await db.Students.FindAsync(studentId)
            ?? throw new KeyNotFoundException("Student not found.");

        student.FirstName = dto.FirstName;
        student.MiddleName = dto.MiddleName;
        student.LastName = dto.LastName;
        student.SecondLastName = dto.SecondLastName;
        student.Phone = dto.Phone;

        await db.SaveChangesAsync();
        return (await GetByIdAsync(studentId))!;
    }

    public async Task DeleteAsync(int studentId)
    {
        var student = await db.Students.FindAsync(studentId)
            ?? throw new KeyNotFoundException("Student not found.");
        db.Students.Remove(student);
        await db.SaveChangesAsync();
    }

    private static StudentDto MapToDto(Domain.Entities.Student s) => new(
        s.Id,
        s.FirstName, s.MiddleName, s.LastName, s.SecondLastName,
        s.Email, s.Phone,
        s.DocumentType?.Code ?? "",
        s.DocumentNumber,
        s.Enrollments.Select(e => new SubjectDto(
            e.Subject.Id, e.Subject.Name, e.Subject.Credits,
            e.Subject.ProfessorSubjects.FirstOrDefault()?.Professor.Name ?? ""
        )).ToList()
    );
}
