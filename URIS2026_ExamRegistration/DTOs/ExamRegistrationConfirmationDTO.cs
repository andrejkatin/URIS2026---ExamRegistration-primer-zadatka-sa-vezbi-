namespace URIS2026_ExamRegistration.DTOs;

public class ExamRegistrationConfirmationDTO
{
    public required DateTime RegistrationDate { get; init; }
    public required StudentDTO Student { get; init; }
    public required SubjectDTO Subject { get; init; }
}
