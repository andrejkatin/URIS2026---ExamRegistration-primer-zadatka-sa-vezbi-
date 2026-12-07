using URIS2026_ExamRegistration.DTOs;

namespace URIS2026_ExamRegistration.Services
{
    public interface IStudentService
    {
        StudentDTO? GetById(Guid studentId);
    }
}
