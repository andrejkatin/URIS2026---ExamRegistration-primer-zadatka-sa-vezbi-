using URIS2026_ExamRegistration.Repositories;
using URIS2026_ExamRegistration.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddSingleton<IExamRegistrationRepository, ExamRegistrationRepository>();
builder.Services.AddSingleton<IExamRegistrationService, ExamRegistrationService>();
// builder.Services.AddSingleton<IStudentService, StudentMockService>();
builder.Services.AddHttpClient<IStudentService, StudentService>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["Services:Student:BaseUrl"] ?? throw new InvalidOperationException("Student service base URL is not configured."));
});
builder.Services.AddHttpClient<ISubjectService, SubjectService>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["Services:Subject:BaseUrl"] ?? throw new InvalidOperationException("Subject service base URL is not configured."));
});
// builder.Services.AddSingleton<ISubjectService, SubjectMockService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
