using Microsoft.Extensions.DependencyInjection;
using StudentRegistration.Application.Interfaces;
using StudentRegistration.Application.Services;

namespace StudentRegistration.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IStudentService, StudentService>();
        services.AddScoped<IEnrollmentService, EnrollmentService>();
        services.AddScoped<ISubjectService, SubjectService>();
        services.AddScoped<IDocumentTypeService, DocumentTypeService>();

        return services;
    }
}
