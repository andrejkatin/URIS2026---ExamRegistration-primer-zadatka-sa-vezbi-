namespace URIS2026_ExamRegistration.Models;

public class ExamRegistration
{
    public required Guid ExamRegistrationId { get; init; }
    public required DateTime RegistrationDate { get; init; }
    public required Guid StudentId { get; init; }
    public required Guid SubjectId { get; init; }
    public required ExamRegistrationStatusVO Status { get; init; }
}
