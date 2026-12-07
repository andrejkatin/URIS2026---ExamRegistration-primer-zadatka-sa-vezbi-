using Microsoft.AspNetCore.Mvc;
using URIS2026_ExamRegistration.DTOs;
using URIS2026_ExamRegistration.Services;

namespace URIS2026_ExamRegistration.Controllers
{
    [ApiController]
    [Route("api/exam-registrations")]
    public class ExamRegistrationsController : ControllerBase
    {
        private readonly IExamRegistrationService _examRegistrationService;

        public ExamRegistrationsController(IExamRegistrationService examRegistrationService)
        {
            _examRegistrationService = examRegistrationService;
        }

        [HttpGet]
        public ActionResult<IEnumerable<ExamRegistrationDTO>> GetAll()
        {
            return Ok(_examRegistrationService.GetAll());
        }

        [HttpGet("{id:guid}")]
        public ActionResult<ExamRegistrationDTO> GetById(Guid id)
        {
            var examRegistration = _examRegistrationService.GetById(id);
            return examRegistration is null ? NotFound() : Ok(examRegistration);
        }

        [HttpPost]
        public ActionResult<ExamRegistrationDTO> Create([FromBody] ExamRegistrationCreateDTO examRegistration)
        {
            if (!_examRegistrationService.ReferencesExist(examRegistration.StudentId, examRegistration.SubjectId))
            {
                return BadRequest();
            }

            var id = _examRegistrationService.Add(examRegistration);
            var createdRegistration = _examRegistrationService.GetById(id)
                ?? throw new InvalidOperationException("The created exam registration could not be retrieved.");

            return CreatedAtAction(nameof(GetById), new { id }, createdRegistration);
        }

        [HttpPut("{id:guid}")]
        public ActionResult<ExamRegistrationConfirmationDTO> Update(
            Guid id,
            [FromBody] ExamRegistrationCreateDTO examRegistration)
        {
            if (!_examRegistrationService.ReferencesExist(examRegistration.StudentId, examRegistration.SubjectId))
            {
                return BadRequest();
            }

            var confirmation = _examRegistrationService.Update(id, examRegistration);
            return confirmation is null ? NotFound() : Ok(confirmation);
        }

        [HttpPatch("{id:guid}/status")]
        public ActionResult<ExamRegistrationConfirmationDTO> UpdateStatus(
            Guid id,
            [FromBody] ExamRegistrationStatusDTO status)
        {
            var confirmation = _examRegistrationService.UpdateStatus(id, status);
            return confirmation is null ? NotFound() : Ok(confirmation);
        }

        [HttpDelete("{id:guid}")]
        public ActionResult<ExamRegistrationConfirmationDTO> Delete(Guid id)
        {
            var confirmation = _examRegistrationService.Delete(id);
            return confirmation is null ? NotFound() : Ok(confirmation);
        }
    }
}
