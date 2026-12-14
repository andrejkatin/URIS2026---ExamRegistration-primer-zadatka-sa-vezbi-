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
        public async Task<ActionResult<IEnumerable<ExamRegistrationDTO>>> GetAll()
        {
            return Ok(await _examRegistrationService.GetAll());
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<ExamRegistrationDTO>> GetById(Guid id)
        {
            var examRegistration = await _examRegistrationService.GetById(id);
            return examRegistration is null ? NotFound() : Ok(examRegistration);
        }

        [HttpPost]
        public async Task<ActionResult<ExamRegistrationDTO>> Create([FromBody] ExamRegistrationCreateDTO examRegistration)
        {
            if (!await _examRegistrationService.ReferencesExist(examRegistration.StudentId, examRegistration.SubjectId))
            {
                return BadRequest();
            }

            var id = await _examRegistrationService.Add(examRegistration);
            var createdRegistration = await _examRegistrationService.GetById(id)
                ?? throw new InvalidOperationException("The created exam registration could not be retrieved.");

            return CreatedAtAction(nameof(GetById), new { id }, createdRegistration);
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult<ExamRegistrationConfirmationDTO>> Update(
            Guid id,
            [FromBody] ExamRegistrationCreateDTO examRegistration)
        {
            if (!await _examRegistrationService.ReferencesExist(examRegistration.StudentId, examRegistration.SubjectId))
            {
                return BadRequest();
            }

            var confirmation = await _examRegistrationService.Update(id, examRegistration);
            return confirmation is null ? NotFound() : Ok(confirmation);
        }

        [HttpPatch("{id:guid}/status")]
        public async Task<ActionResult<ExamRegistrationConfirmationDTO>> UpdateStatus(
            Guid id,
            [FromBody] ExamRegistrationStatusDTO status)
        {
            var confirmation = await _examRegistrationService.UpdateStatus(id, status);
            return confirmation is null ? NotFound() : Ok(confirmation);
        }

        [HttpDelete("{id:guid}")]
        public async Task<ActionResult<ExamRegistrationConfirmationDTO>> Delete(Guid id)
        {
            var confirmation = await _examRegistrationService.Delete(id);
            return confirmation is null ? NotFound() : Ok(confirmation);
        }
    }
}
