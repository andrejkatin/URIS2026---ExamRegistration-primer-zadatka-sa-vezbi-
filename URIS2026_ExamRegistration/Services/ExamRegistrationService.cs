using URIS2026_ExamRegistration.DTOs;
using URIS2026_ExamRegistration.Models;
using URIS2026_ExamRegistration.Repositories;

namespace URIS2026_ExamRegistration.Services
{
    public class ExamRegistrationService : IExamRegistrationService
    {
        private readonly IExamRegistrationRepository _repository;
        private readonly IStudentService _studentService;
        private readonly ISubjectService _subjectService;

        public ExamRegistrationService(
            IExamRegistrationRepository repository,
            IStudentService studentService,
            ISubjectService subjectService)
        {
            _repository = repository;
            _studentService = studentService;
            _subjectService = subjectService;
        }

        public IEnumerable<ExamRegistrationDTO> GetAll()
        {
            return _repository.GetAll().Select(ToDTO).ToList();
        }

        public ExamRegistrationDTO? GetById(Guid id)
        {
            var examRegistration = _repository.GetById(id);
            return examRegistration is null ? null : ToDTO(examRegistration);
        }

        public Guid Add(ExamRegistrationCreateDTO examRegistration)
        {
            if (!ReferencesExist(examRegistration.StudentId, examRegistration.SubjectId))
            {
                throw new ArgumentException("The referenced student or subject does not exist.", nameof(examRegistration));
            }

            var model = new ExamRegistration
            {
                ExamRegistrationId = Guid.NewGuid(),
                RegistrationDate = examRegistration.RegistrationDate,
                StudentId = examRegistration.StudentId,
                SubjectId = examRegistration.SubjectId,
                Status = new ExamRegistrationStatusVO(examRegistration.Status.Status)
            };

            _repository.Add(model);
            return model.ExamRegistrationId;
        }

        public ExamRegistrationConfirmationDTO? Update(Guid id, ExamRegistrationCreateDTO examRegistration)
        {
            var existing = _repository.GetById(id);
            if (existing is null)
            {
                return null;
            }

            if (!ReferencesExist(examRegistration.StudentId, examRegistration.SubjectId))
            {
                throw new ArgumentException("The referenced student or subject does not exist.", nameof(examRegistration));
            }

            var updated = new ExamRegistration
            {
                ExamRegistrationId = id,
                RegistrationDate = examRegistration.RegistrationDate,
                StudentId = examRegistration.StudentId,
                SubjectId = examRegistration.SubjectId,
                Status = new ExamRegistrationStatusVO(examRegistration.Status.Status)
            };

            return _repository.Update(updated) ? ToConfirmationDTO(updated) : null;
        }

        public ExamRegistrationConfirmationDTO? UpdateStatus(Guid id, ExamRegistrationStatusDTO status)
        {
            var existing = _repository.GetById(id);
            if (existing is null || !_repository.UpdateStatus(id, new ExamRegistrationStatusVO(status.Status)))
            {
                return null;
            }

            var updated = _repository.GetById(id);
            return updated is null ? null : ToConfirmationDTO(updated);
        }

        public ExamRegistrationConfirmationDTO? Delete(Guid id)
        {
            var existing = _repository.GetById(id);
            if (existing is null || !_repository.Delete(id))
            {
                return null;
            }

            return ToConfirmationDTO(existing);
        }

        public bool ReferencesExist(Guid studentId, Guid subjectId)
        {
            var student = _studentService.GetById(studentId);
            var subject = _subjectService.GetById(subjectId);
            return student is not null && subject is not null;
        }

        private ExamRegistrationDTO ToDTO(ExamRegistration examRegistration)
        {
            return new ExamRegistrationDTO
            {
                RegistrationDate = examRegistration.RegistrationDate,
                Student = GetStudent(examRegistration.StudentId),
                Subject = GetSubject(examRegistration.SubjectId),
                Status = new ExamRegistrationStatusDTO { Status = examRegistration.Status.Status }
            };
        }

        private ExamRegistrationConfirmationDTO ToConfirmationDTO(ExamRegistration examRegistration)
        {
            return new ExamRegistrationConfirmationDTO
            {
                RegistrationDate = examRegistration.RegistrationDate,
                Student = GetStudent(examRegistration.StudentId),
                Subject = GetSubject(examRegistration.SubjectId)
            };
        }

        private StudentDTO GetStudent(Guid studentId)
        {
            return _studentService.GetById(studentId)
                ?? throw new InvalidOperationException($"Student '{studentId}' does not exist.");
        }

        private SubjectDTO GetSubject(Guid subjectId)
        {
            return _subjectService.GetById(subjectId)
                ?? throw new InvalidOperationException($"Subject '{subjectId}' does not exist.");
        }
    }
}
