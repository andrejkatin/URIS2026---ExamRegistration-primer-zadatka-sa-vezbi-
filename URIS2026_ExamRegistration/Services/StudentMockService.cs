using URIS2026_ExamRegistration.DTOs;

namespace URIS2026_ExamRegistration.Services
{
    public class StudentMockService : IStudentService
    {
        private readonly List<(Guid Id, StudentDTO Student)> _students =
        [
            (Guid.Parse("11111111-1111-1111-1111-111111111111"), new StudentDTO { IndexNumber = "IT 1/2024" }),
            (Guid.Parse("22222222-2222-2222-2222-222222222222"), new StudentDTO { IndexNumber = "IT 2/2024" }),
            (Guid.Parse("33333333-3333-3333-3333-333333333333"), new StudentDTO { IndexNumber = "IT 3/2024" })
        ];

        public Task<StudentDTO?> GetById(Guid studentId)
        {
            var student = _students
                .Where(student => student.Id == studentId)
                .Select(student => student.Student)
                .FirstOrDefault();

            return Task.FromResult(student);
        }
    }
}
