using URIS2026_ExamRegistration.Models;

namespace URIS2026_ExamRegistration.Repositories
{
    public class ExamRegistrationRepository : IExamRegistrationRepository
    {
        private readonly List<ExamRegistration> _examRegistrations =
        [
            new ExamRegistration
            {
                ExamRegistrationId = Guid.NewGuid(),
                RegistrationDate = DateTime.UtcNow,
                StudentId = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                SubjectId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                Status = new ExamRegistrationStatusVO("Pending")
            },
            new ExamRegistration
            {
                ExamRegistrationId = Guid.NewGuid(),
                RegistrationDate = DateTime.UtcNow,
                StudentId = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                SubjectId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                Status = new ExamRegistrationStatusVO("Pending")
            }
        ];

        public IEnumerable<ExamRegistration> GetAll()
        {
            return _examRegistrations.ToList();
        }

        public ExamRegistration? GetById(Guid id)
        {
            return _examRegistrations.FirstOrDefault(registration => registration.ExamRegistrationId == id);
        }

        public void Add(ExamRegistration examRegistration)
        {
            _examRegistrations.Add(examRegistration);
        }

        public bool Update(ExamRegistration examRegistration)
        {
            var index = _examRegistrations.FindIndex(registration => registration.ExamRegistrationId == examRegistration.ExamRegistrationId);
            if (index < 0)
            {
                return false;
            }

            _examRegistrations[index] = examRegistration;
            return true;
        }

        public bool UpdateStatus(Guid id, ExamRegistrationStatusVO status)
        {
            var index = _examRegistrations.FindIndex(registration => registration.ExamRegistrationId == id);
            if (index < 0)
            {
                return false;
            }

            var registration = _examRegistrations[index];
            _examRegistrations[index] = new ExamRegistration
            {
                ExamRegistrationId = registration.ExamRegistrationId,
                RegistrationDate = registration.RegistrationDate,
                StudentId = registration.StudentId,
                SubjectId = registration.SubjectId,
                Status = status
            };
            return true;
        }

        public bool Delete(Guid id)
        {
            var index = _examRegistrations.FindIndex(registration => registration.ExamRegistrationId == id);
            if (index < 0)
            {
                return false;
            }

            _examRegistrations.RemoveAt(index);
            return true;
        }
    }
}
