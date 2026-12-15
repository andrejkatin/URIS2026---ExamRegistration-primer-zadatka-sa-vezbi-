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

        public async Task<IEnumerable<ExamRegistrationDTO>> GetAll()
        {
            var registrations = new List<ExamRegistrationDTO>();
            foreach (var examRegistration in await _repository.GetAll())
            {
                registrations.Add(await ToDTO(examRegistration));
            }

            return registrations;
        }

        public async Task<ExamRegistrationDTO?> GetById(Guid id)
        {
            var examRegistration = await _repository.GetById(id);
            return examRegistration is null ? null : await ToDTO(examRegistration);
        }

        public async Task<Guid> Add(ExamRegistrationCreateDTO examRegistration)
        {
            if (!await ReferencesExist(examRegistration.StudentId, examRegistration.SubjectId))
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

            await _repository.Add(model);
            return model.ExamRegistrationId;
        }

        public async Task<ExamRegistrationConfirmationDTO?> Update(Guid id, ExamRegistrationCreateDTO examRegistration)
        {
            var existing = await _repository.GetById(id);
            if (existing is null)
            {
                return null;
            }

            if (!await ReferencesExist(examRegistration.StudentId, examRegistration.SubjectId))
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

            return await _repository.Update(updated) ? await ToConfirmationDTO(updated) : null;
        }

        public async Task<ExamRegistrationConfirmationDTO?> UpdateStatus(Guid id, ExamRegistrationStatusDTO status)
        {
            var existing = await _repository.GetById(id);
            if (existing is null || !await _repository.UpdateStatus(id, new ExamRegistrationStatusVO(status.Status)))
            {
                return null;
            }

            var updated = await _repository.GetById(id);
            return updated is null ? null : await ToConfirmationDTO(updated);
        }

        public async Task<ExamRegistrationConfirmationDTO?> Delete(Guid id)
        {
            var existing = await _repository.GetById(id);
            if (existing is null || !await _repository.Delete(id))
            {
                return null;
            }

            return await ToConfirmationDTO(existing);
        }

        public async Task<bool> ReferencesExist(Guid studentId, Guid subjectId)
        {
            var student = await _studentService.GetById(studentId);
            var subject = await _subjectService.GetById(subjectId);
            return student is not null && subject is not null;
        }

        private async Task<ExamRegistrationDTO> ToDTO(ExamRegistration examRegistration)
        {
            return new ExamRegistrationDTO
            {
                RegistrationDate = examRegistration.RegistrationDate,
                Student = await GetStudent(examRegistration.StudentId),
                Subject = await GetSubject(examRegistration.SubjectId),
                Status = new ExamRegistrationStatusDTO { Status = examRegistration.Status.Status }
            };
        }

        private async Task<ExamRegistrationConfirmationDTO> ToConfirmationDTO(ExamRegistration examRegistration)
        {
            return new ExamRegistrationConfirmationDTO
            {
                RegistrationDate = examRegistration.RegistrationDate,
                Student = await GetStudent(examRegistration.StudentId),
                Subject = await GetSubject(examRegistration.SubjectId)
            };
        }

        private async Task<StudentDTO> GetStudent(Guid studentId)
        {
            return await _studentService.GetById(studentId)
                ?? throw new InvalidOperationException($"Student '{studentId}' does not exist.");
        }

        private async Task<SubjectDTO> GetSubject(Guid subjectId)
        {
            return await _subjectService.GetById(subjectId)
                ?? throw new InvalidOperationException($"Subject '{subjectId}' does not exist.");
        }
    }
}
