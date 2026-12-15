using Microsoft.EntityFrameworkCore;
using URIS2026_ExamRegistration.Models;

namespace URIS2026_ExamRegistration.Data;

public class ExamRegistrationContext(DbContextOptions<ExamRegistrationContext> options) : DbContext(options)
{
    private static readonly Guid FirstExamRegistrationId = Guid.Parse("33333333-3333-3333-3333-333333333333");
    private static readonly Guid SecondExamRegistrationId = Guid.Parse("44444444-4444-4444-4444-444444444444");

    public DbSet<ExamRegistration> ExamRegistrations => Set<ExamRegistration>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder
            .UseSeeding((context, _) => Seed(context))
            .UseAsyncSeeding(SeedAsync);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new ExamRegistrationConfiguration());
    }

    private static void Seed(DbContext context)
    {
        var registrations = context.Set<ExamRegistration>();
        var added = false;

        foreach (var registration in CreateSeedRegistrations())
        {
            if (registrations.Any(existing => existing.ExamRegistrationId == registration.ExamRegistrationId))
            {
                continue;
            }

            registrations.Add(registration);
            added = true;
        }

        if (added)
        {
            context.SaveChanges();
        }
    }

    private static async Task SeedAsync(DbContext context, bool _, CancellationToken cancellationToken)
    {
        var registrations = context.Set<ExamRegistration>();
        var added = false;

        foreach (var registration in CreateSeedRegistrations())
        {
            if (await registrations.AnyAsync(existing => existing.ExamRegistrationId == registration.ExamRegistrationId, cancellationToken))
            {
                continue;
            }

            registrations.Add(registration);
            added = true;
        }

        if (added)
        {
            await context.SaveChangesAsync(cancellationToken);
        }
    }

    private static ExamRegistration[] CreateSeedRegistrations()
    {
        var registrationDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        return
        [
            new ExamRegistration
            {
                ExamRegistrationId = FirstExamRegistrationId,
                RegistrationDate = registrationDate,
                StudentId = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                SubjectId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                Status = new ExamRegistrationStatusVO("Registered")
            },
            new ExamRegistration
            {
                ExamRegistrationId = SecondExamRegistrationId,
                RegistrationDate = registrationDate,
                StudentId = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                SubjectId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                Status = new ExamRegistrationStatusVO("Registered")
            }
        ];
    }
}