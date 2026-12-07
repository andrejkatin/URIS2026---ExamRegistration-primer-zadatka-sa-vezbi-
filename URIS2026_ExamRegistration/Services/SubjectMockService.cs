using URIS2026_ExamRegistration.DTOs;

namespace URIS2026_ExamRegistration.Services
{
    public class SubjectMockService : ISubjectService
    {
        private readonly List<(Guid Id, SubjectDTO Subject)> _subjects =
        [
            (Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), new SubjectDTO { SubjectCode = "URIS" }),
            (Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), new SubjectDTO { SubjectCode = "BP" }),
            (Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc"), new SubjectDTO { SubjectCode = "OOP" })
        ];

        public SubjectDTO? GetById(Guid subjectId)
        {
            return _subjects
                .Where(subject => subject.Id == subjectId)
                .Select(subject => subject.Subject)
                .FirstOrDefault();
        }
    }
}
