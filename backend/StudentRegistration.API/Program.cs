using StudentRegistration.Application;
using StudentRegistration.Infrastructure;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();
builder.Services.AddControllers();
var app = builder.Build();
app.MapControllers();
app.Run();
