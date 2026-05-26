using Microsoft.AspNetCore.Mvc;
using StudentRegistration.Application.Interfaces;

namespace StudentRegistration.API.Controllers;

[ApiController]
[Route("api/document-types")]
public class DocumentTypesController(IDocumentTypeService documentTypeService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await documentTypeService.GetAllAsync());
}
