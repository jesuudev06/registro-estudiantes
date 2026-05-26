using Microsoft.EntityFrameworkCore;
using StudentRegistration.Application.DTOs.DocumentTypes;
using StudentRegistration.Application.Interfaces;
using StudentRegistration.Infrastructure.Data;

namespace StudentRegistration.Application.Services;

public class DocumentTypeService(AppDbContext db) : IDocumentTypeService
{
    public async Task<List<DocumentTypeDto>> GetAllAsync() =>
        await db.DocumentTypes
            .Select(d => new DocumentTypeDto(d.Id, d.Code, d.Name))
            .ToListAsync();
}
