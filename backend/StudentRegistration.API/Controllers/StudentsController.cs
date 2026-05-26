using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentRegistration.Application.DTOs.Students;
using StudentRegistration.Application.Interfaces;

namespace StudentRegistration.API.Controllers;

[ApiController]
[Route("api/students")]
[Authorize]
public class StudentsController(IStudentService studentService) : ControllerBase
{
    private int CurrentStudentId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await studentService.GetAllAsync());

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string q) =>
        Ok(await studentService.SearchAsync(q));

    [HttpGet("me")]
    public async Task<IActionResult> GetMe() =>
        Ok(await studentService.GetByIdAsync(CurrentStudentId));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var student = await studentService.GetByIdAsync(id);
        return student is null ? NotFound() : Ok(student);
    }

    [HttpPut("me")]
    public async Task<IActionResult> Update(UpdateStudentDto dto)
    {
        try { return Ok(await studentService.UpdateAsync(CurrentStudentId, dto)); }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    [HttpDelete("me")]
    public async Task<IActionResult> Delete()
    {
        await studentService.DeleteAsync(CurrentStudentId);
        return NoContent();
    }
}
