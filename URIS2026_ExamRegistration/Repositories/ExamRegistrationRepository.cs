using Microsoft.EntityFrameworkCore;
using URIS2026_ExamRegistration.Data;
using URIS2026_ExamRegistration.Models;

namespace URIS2026_ExamRegistration.Repositories
{
    public class ExamRegistrationRepository : IExamRegistrationRepository
    {
        private readonly ExamRegistrationContext _context;

        public ExamRegistrationRepository(ExamRegistrationContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ExamRegistration>> GetAll()
        {
            return await _context.ExamRegistrations.ToListAsync();
        }

        public async Task<ExamRegistration?> GetById(Guid id)
        {
            return await _context.ExamRegistrations.FirstOrDefaultAsync(registration => registration.ExamRegistrationId == id);
        }

        public async Task Add(ExamRegistration examRegistration)
        {
            _context.ExamRegistrations.Add(examRegistration);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> Update(ExamRegistration examRegistration)
        {
            var existing = await _context.ExamRegistrations.FirstOrDefaultAsync(
                registration => registration.ExamRegistrationId == examRegistration.ExamRegistrationId);
            if (existing is null)
            {
                return false;
            }

            var entry = _context.Entry(existing);
            entry.Property(registration => registration.RegistrationDate).CurrentValue = examRegistration.RegistrationDate;
            entry.Property(registration => registration.StudentId).CurrentValue = examRegistration.StudentId;
            entry.Property(registration => registration.SubjectId).CurrentValue = examRegistration.SubjectId;
            entry.ComplexProperty(registration => registration.Status)
                .Property(status => status.Status)
                .CurrentValue = examRegistration.Status.Status;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateStatus(Guid id, ExamRegistrationStatusVO status)
        {
            var existing = await _context.ExamRegistrations.FirstOrDefaultAsync(registration => registration.ExamRegistrationId == id);
            if (existing is null)
            {
                return false;
            }

            _context.Entry(existing)
                .ComplexProperty(registration => registration.Status)
                .Property(value => value.Status)
                .CurrentValue = status.Status;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> Delete(Guid id)
        {
            var existing = await _context.ExamRegistrations.FirstOrDefaultAsync(registration => registration.ExamRegistrationId == id);
            if (existing is null)
            {
                return false;
            }

            _context.ExamRegistrations.Remove(existing);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
