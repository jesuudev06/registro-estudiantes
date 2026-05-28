using Microsoft.EntityFrameworkCore;
using StudentRegistration.Application.DTOs.Subjects;
using StudentRegistration.Application.Interfaces;
using StudentRegistration.Infrastructure.Data;

namespace StudentRegistration.Application.Services;

public class SubjectService(AppDbContext db) : ISubjectService
{
    public async Task<List<SubjectDto>> GetAllAsync(string? search = null)
    {
        var query = db.Subjects
            .Include(s => s.ProfessorSubjects).ThenInclude(ps => ps.Professor)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(s =>
                s.Name.ToLower().Contains(term) ||
                s.ProfessorSubjects.Any(ps => ps.Professor.Name.ToLower().Contains(term)));
        }

        return await query
            .Select(s => new SubjectDto(
                s.Id, s.Name, s.Credits,
                s.ProfessorSubjects.FirstOrDefault()!.Professor.Name))
            .ToListAsync();
    }
}
