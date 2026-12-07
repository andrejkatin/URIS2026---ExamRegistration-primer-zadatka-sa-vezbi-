namespace URIS2026_ExamRegistration.DTOs;

public class ExamRegistrationCreateDTO
{
    public required DateTime RegistrationDate { get; init; }
    public required Guid StudentId { get; init; }
    public required Guid SubjectId { get; init; }
    public required ExamRegistrationStatusDTO Status { get; init; }
}
