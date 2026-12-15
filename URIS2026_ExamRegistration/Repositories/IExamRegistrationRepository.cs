using URIS2026_ExamRegistration.Models;

namespace URIS2026_ExamRegistration.Repositories
{
    public interface IExamRegistrationRepository
    {
        Task<IEnumerable<ExamRegistration>> GetAll();
        Task<ExamRegistration?> GetById(Guid id);
        Task Add(ExamRegistration examRegistration);
        Task<bool> Update(ExamRegistration examRegistration);
        Task<bool> UpdateStatus(Guid id, ExamRegistrationStatusVO status);
        Task<bool> Delete(Guid id);
    }
}
