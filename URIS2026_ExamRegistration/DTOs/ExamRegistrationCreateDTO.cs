using System.ComponentModel.DataAnnotations;

namespace URIS2026_ExamRegistration.DTOs;

public class ExamRegistrationCreateDTO : IValidatableObject
{
    [Required]
    public required DateTime RegistrationDate { get; init; }

    [Required]
    public required Guid StudentId { get; init; }

    [Required]
    public required Guid SubjectId { get; init; }

    [Required]
    public required ExamRegistrationStatusDTO Status { get; init; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (StudentId == Guid.Empty)
        {
            yield return new ValidationResult("StudentId must not be an empty Guid.", [nameof(StudentId)]);
        }

        if (SubjectId == Guid.Empty)
        {
            yield return new ValidationResult("SubjectId must not be an empty Guid.", [nameof(SubjectId)]);
        }

        if (RegistrationDate > DateTime.UtcNow)
        {
            yield return new ValidationResult("RegistrationDate must not be in the future.", [nameof(RegistrationDate)]);
        }
    }
}
