using URIS2026_ExamRegistration.Models;

namespace URIS2026_ExamRegistration.Repositories
{
    public interface IExamRegistrationRepository
    {
        IEnumerable<ExamRegistration> GetAll();
        ExamRegistration? GetById(Guid id);
        void Add(ExamRegistration examRegistration);
        bool Update(ExamRegistration examRegistration);
        bool UpdateStatus(Guid id, ExamRegistrationStatusVO status);
        bool Delete(Guid id);
    }
}
