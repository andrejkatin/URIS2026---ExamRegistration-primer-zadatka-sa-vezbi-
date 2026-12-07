using URIS2026_ExamRegistration.DTOs;

namespace URIS2026_ExamRegistration.Services
{
    public interface IExamRegistrationService
    {
        IEnumerable<ExamRegistrationDTO> GetAll();
        ExamRegistrationDTO? GetById(Guid id);
        Guid Add(ExamRegistrationCreateDTO examRegistration);
        ExamRegistrationConfirmationDTO? Update(Guid id, ExamRegistrationCreateDTO examRegistration);
        ExamRegistrationConfirmationDTO? UpdateStatus(Guid id, ExamRegistrationStatusDTO status);
        ExamRegistrationConfirmationDTO? Delete(Guid id);
        bool ReferencesExist(Guid studentId, Guid subjectId);
    }
}
