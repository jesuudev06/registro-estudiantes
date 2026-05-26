using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentRegistration.Application.Interfaces;

namespace StudentRegistration.API.Controllers;

[ApiController]
[Route("api/subjects")]
[Authorize]
public class SubjectsController(ISubjectService subjectService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await subjectService.GetAllAsync());
}
