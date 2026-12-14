using URIS2026_ExamRegistration.DTOs;

namespace URIS2026_ExamRegistration.Services
{
    public interface IExamRegistrationService
    {
        Task<IEnumerable<ExamRegistrationDTO>> GetAll();
        Task<ExamRegistrationDTO?> GetById(Guid id);
        Task<Guid> Add(ExamRegistrationCreateDTO examRegistration);
        Task<ExamRegistrationConfirmationDTO?> Update(Guid id, ExamRegistrationCreateDTO examRegistration);
        Task<ExamRegistrationConfirmationDTO?> UpdateStatus(Guid id, ExamRegistrationStatusDTO status);
        Task<ExamRegistrationConfirmationDTO?> Delete(Guid id);
        Task<bool> ReferencesExist(Guid studentId, Guid subjectId);
    }
}
