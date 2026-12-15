using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using URIS2026_ExamRegistration.Models;

namespace URIS2026_ExamRegistration.Data;

public class ExamRegistrationConfiguration : IEntityTypeConfiguration<ExamRegistration>
{
    public void Configure(EntityTypeBuilder<ExamRegistration> builder)
    {
        builder.ToTable("ExamRegistration");
        builder.HasKey(registration => registration.ExamRegistrationId);

        builder.Property(registration => registration.RegistrationDate).IsRequired();
        builder.Property(registration => registration.StudentId).IsRequired();
        builder.Property(registration => registration.SubjectId).IsRequired();

        builder.ComplexProperty(registration => registration.Status, status =>
        {
            status.Property(value => value.Status)
                .HasColumnName("Status")
                .IsRequired();
        });
    }
}