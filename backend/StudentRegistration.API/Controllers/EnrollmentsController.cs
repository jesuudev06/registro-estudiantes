using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentRegistration.Application.DTOs.Enrollments;
using StudentRegistration.Application.Interfaces;

namespace StudentRegistration.API.Controllers;

[ApiController]
[Route("api/enrollments")]
[Authorize]
public class EnrollmentsController(IEnrollmentService enrollmentService) : ControllerBase
{
    private int CurrentStudentId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet("me")]
    public async Task<IActionResult> GetMine() =>
        Ok(await enrollmentService.GetMyEnrollmentsAsync(CurrentStudentId));

    [HttpPost]
    public async Task<IActionResult> Enroll(CreateEnrollmentDto dto)
    {
        try { return Ok(await enrollmentService.EnrollAsync(CurrentStudentId, dto)); }
        catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpDelete("{subjectId:int}")]
    public async Task<IActionResult> Unenroll(int subjectId)
    {
        try { await enrollmentService.UnenrollAsync(CurrentStudentId, subjectId); return NoContent(); }
        catch (KeyNotFoundException) { return NotFound(); }
    }

    [HttpGet("subject/{subjectId:int}/classmates")]
    public async Task<IActionResult> GetClassmates(int subjectId)
    {
        try { return Ok(await enrollmentService.GetClassmatesAsync(CurrentStudentId, subjectId)); }
        catch (UnauthorizedAccessException) { return Forbid(); }
    }
}
