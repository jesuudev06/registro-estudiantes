using Microsoft.EntityFrameworkCore;
using StudentRegistration.Application.DTOs.Enrollments;
using StudentRegistration.Application.DTOs.Subjects;
using StudentRegistration.Application.Interfaces;
using StudentRegistration.Domain.Entities;
using StudentRegistration.Infrastructure.Data;

namespace StudentRegistration.Application.Services;

public class EnrollmentService(AppDbContext db) : IEnrollmentService
{
    public async Task<List<EnrollmentDto>> GetMyEnrollmentsAsync(int studentId)
    {
        var enrollments = await db.Enrollments
            .Where(e => e.StudentId == studentId)
            .Include(e => e.Subject)
                .ThenInclude(s => s.ProfessorSubjects)
                    .ThenInclude(ps => ps.Professor)
            .ToListAsync();

        var totalCredits = enrollments.Sum(e => e.Subject.Credits);

        return enrollments.Select(e => new EnrollmentDto(
            e.Id,
            new SubjectDto(e.Subject.Id, e.Subject.Name, e.Subject.Credits,
                e.Subject.ProfessorSubjects.FirstOrDefault()?.Professor.Name ?? ""),
            totalCredits
        )).ToList();
    }

    public async Task<EnrollmentDto> EnrollAsync(int studentId, CreateEnrollmentDto dto)
    {
        var currentEnrollments = await db.Enrollments
            .Where(e => e.StudentId == studentId)
            .Include(e => e.Subject).ThenInclude(s => s.ProfessorSubjects)
            .ToListAsync();

        if (currentEnrollments.Count >= 3)
            throw new InvalidOperationException("Cannot enroll in more than 3 subjects.");

        if (currentEnrollments.Any(e => e.SubjectId == dto.SubjectId))
            throw new InvalidOperationException("Already enrolled in this subject.");

        var newSubjectProfessorIds = await db.ProfessorSubjects
            .Where(ps => ps.SubjectId == dto.SubjectId)
            .Select(ps => ps.ProfessorId)
            .ToListAsync();

        var enrolledProfessorIds = currentEnrollments
            .SelectMany(e => e.Subject.ProfessorSubjects.Select(ps => ps.ProfessorId))
            .ToList();

        if (newSubjectProfessorIds.Intersect(enrolledProfessorIds).Any())
            throw new InvalidOperationException("Cannot enroll in two subjects from the same professor.");

        var enrollment = new Enrollment { StudentId = studentId, SubjectId = dto.SubjectId };
        db.Enrollments.Add(enrollment);
        await db.SaveChangesAsync();

        var subject = await db.Subjects
            .Include(s => s.ProfessorSubjects).ThenInclude(ps => ps.Professor)
            .FirstAsync(s => s.Id == dto.SubjectId);

        var totalCredits = currentEnrollments.Sum(e => e.Subject.Credits) + subject.Credits;

        return new EnrollmentDto(
            enrollment.Id,
            new SubjectDto(subject.Id, subject.Name, subject.Credits,
                subject.ProfessorSubjects.FirstOrDefault()?.Professor.Name ?? ""),
            totalCredits
        );
    }

    public async Task UnenrollAsync(int studentId, int subjectId)
    {
        var enrollment = await db.Enrollments
            .FirstOrDefaultAsync(e => e.StudentId == studentId && e.SubjectId == subjectId)
            ?? throw new KeyNotFoundException("Enrollment not found.");

        db.Enrollments.Remove(enrollment);
        await db.SaveChangesAsync();
    }

    public async Task<List<string>> GetClassmatesAsync(int studentId, int subjectId)
    {
        var isEnrolled = await db.Enrollments
            .AnyAsync(e => e.StudentId == studentId && e.SubjectId == subjectId);

        if (!isEnrolled)
            throw new UnauthorizedAccessException("You are not enrolled in this subject.");

        return await db.Enrollments
            .Where(e => e.SubjectId == subjectId && e.StudentId != studentId)
            .Include(e => e.Student)
            .Select(e => $"{e.Student.FirstName} {e.Student.LastName}")
            .ToListAsync();
    }
}
