using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using StudentRegistration.Application.DTOs.Auth;
using StudentRegistration.Application.Interfaces;
using StudentRegistration.Domain.Entities;
using StudentRegistration.Infrastructure.Data;

namespace StudentRegistration.Application.Services;

public class AuthService(AppDbContext db, IConfiguration config) : IAuthService
{
    public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
    {
        if (await db.Students.AnyAsync(s => s.Email == dto.Email))
            throw new InvalidOperationException("Email already registered.");

        if (await db.Students.AnyAsync(s => s.DocumentNumber == dto.DocumentNumber))
            throw new InvalidOperationException("Document number already registered.");

        var student = new Student
        {
            FirstName = dto.FirstName,
            MiddleName = dto.MiddleName,
            LastName = dto.LastName,
            SecondLastName = dto.SecondLastName,
            Email = dto.Email,
            Phone = dto.Phone,
            DocumentTypeId = dto.DocumentTypeId,
            DocumentNumber = dto.DocumentNumber,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password)
        };

        db.Students.Add(student);
        await db.SaveChangesAsync();
        return new AuthResponseDto(GenerateToken(student), student.Id, $"{student.FirstName} {student.LastName}", student.Email);
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
    {
        var student = await db.Students.FirstOrDefaultAsync(s => s.Email == dto.Email)
            ?? throw new UnauthorizedAccessException("Invalid credentials.");

        if (!BCrypt.Net.BCrypt.Verify(dto.Password, student.PasswordHash))
            throw new UnauthorizedAccessException("Invalid credentials.");

        return new AuthResponseDto(GenerateToken(student), student.Id, $"{student.FirstName} {student.LastName}", student.Email);
    }

    private string GenerateToken(Student student)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, student.Id.ToString()),
            new Claim(ClaimTypes.Email, student.Email),
            new Claim(ClaimTypes.Name, $"{student.FirstName} {student.LastName}")
        };
        var token = new JwtSecurityToken(
            issuer: config["Jwt:Issuer"],
            audience: config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(double.Parse(config["Jwt:ExpiryMinutes"]!)),
            signingCredentials: creds
        );
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
