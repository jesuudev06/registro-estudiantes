using StudentRegistration.Application.DTOs.DocumentTypes;

namespace StudentRegistration.Application.Interfaces;

public interface IDocumentTypeService
{
    Task<List<DocumentTypeDto>> GetAllAsync();
}
