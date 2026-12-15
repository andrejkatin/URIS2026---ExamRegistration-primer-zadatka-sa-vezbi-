using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using URIS2026_ExamRegistration.Data;
using URIS2026_ExamRegistration.Repositories;
using URIS2026_ExamRegistration.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
//builder.Services.AddSingleton<IExamRegistrationRepository, ExamRegistrationRepository>();
//builder.Services.AddSingleton<IExamRegistrationService, ExamRegistrationService>();
builder.Services.AddDbContext<ExamRegistrationContext>(options =>
        options.UseSqlServer(builder.Configuration.GetConnectionString("ExamRegistrationDb")));
builder.Services.AddScoped<IExamRegistrationRepository, ExamRegistrationRepository>();
builder.Services.AddScoped<IExamRegistrationService, ExamRegistrationService>();

builder.Services.AddProblemDetails();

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

app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/openapi/v1.json", "ExamRegistration v1");
});

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
