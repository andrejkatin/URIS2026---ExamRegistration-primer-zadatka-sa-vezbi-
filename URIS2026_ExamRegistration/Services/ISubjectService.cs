using URIS2026_ExamRegistration.DTOs;

namespace URIS2026_ExamRegistration.Services
{
    public interface ISubjectService
    {
        Task<SubjectDTO?> GetById(Guid subjectId);
    }
}
