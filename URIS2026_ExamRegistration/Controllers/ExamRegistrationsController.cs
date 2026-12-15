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

        /// <summary>Vraća sve prijave ispita.</summary>
        /// <response code="200">Vraća listu prijava ispita.</response>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<ExamRegistrationDTO>), 200)]
        public async Task<ActionResult<IEnumerable<ExamRegistrationDTO>>> GetAll()
        {
            return Ok(await _examRegistrationService.GetAll());
        }

        /// <summary>Vraća prijavu ispita sa zadatim identifikatorom.</summary>
        /// <param name="id">Identifikator prijave ispita.</param>
        /// <response code="200">Vraća pronađenu prijavu ispita.</response>
        /// <response code="404">Prijava ispita nije pronađena ili identifikator nije ispravan Guid.</response>
        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(ExamRegistrationDTO), 200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<ExamRegistrationDTO>> GetById(Guid id)
        {
            var examRegistration = await _examRegistrationService.GetById(id);
            return examRegistration is null ? NotFound() : Ok(examRegistration);
        }

        /// <summary>Kreira novu prijavu ispita.</summary>
        /// <param name="examRegistration">Podaci za kreiranje prijave ispita.</param>
        /// <response code="201">Prijava je kreirana; vraća se prijava i njena lokacija.</response>
        /// <response code="400">Ulaz nije ispravan ili navedeni student/predmet ne postoji; vraća se Problem Details.</response>
        [HttpPost]
        [ProducesResponseType(typeof(ExamRegistrationDTO), 201)]
        [ProducesResponseType(typeof(ProblemDetails), 400)]
        public async Task<ActionResult<ExamRegistrationDTO>> Create([FromBody] ExamRegistrationCreateDTO examRegistration)
        {
            if (!await _examRegistrationService.ReferencesExist(examRegistration.StudentId, examRegistration.SubjectId))
            {
                return Problem(
                    detail: "The specified student or subject does not exist.",
                    statusCode: 400);
            }

            var id = await _examRegistrationService.Add(examRegistration);
            var createdRegistration = await _examRegistrationService.GetById(id)
                ?? throw new InvalidOperationException("The created exam registration could not be retrieved.");

            return CreatedAtAction(nameof(GetById), new { id }, createdRegistration);
        }

        /// <summary>Menja podatke postojeće prijave ispita.</summary>
        /// <param name="id">Identifikator prijave ispita.</param>
        /// <param name="examRegistration">Novi podaci prijave ispita.</param>
        /// <response code="200">Vraća potvrdu izmenjene prijave ispita.</response>
        /// <response code="400">Ulaz nije ispravan ili navedeni student/predmet ne postoji; vraća se Problem Details.</response>
        /// <response code="404">Prijava ispita nije pronađena ili identifikator nije ispravan Guid.</response>
        [HttpPut("{id:guid}")]
        [ProducesResponseType(typeof(ExamRegistrationConfirmationDTO), 200)]
        [ProducesResponseType(typeof(ProblemDetails), 400)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<ExamRegistrationConfirmationDTO>> Update(
            Guid id,
            [FromBody] ExamRegistrationCreateDTO examRegistration)
        {
            if (!await _examRegistrationService.ReferencesExist(examRegistration.StudentId, examRegistration.SubjectId))
            {
                return Problem(
                    detail: "The specified student or subject does not exist.",
                    statusCode: 400);
            }

            var confirmation = await _examRegistrationService.Update(id, examRegistration);
            return confirmation is null ? NotFound() : Ok(confirmation);
        }

        /// <summary>Menja status postojeće prijave ispita.</summary>
        /// <param name="id">Identifikator prijave ispita.</param>
        /// <param name="status">Novi status prijave ispita.</param>
        /// <response code="200">Vraća potvrdu prijave sa izmenjenim statusom.</response>
        /// <response code="400">Ulaz nije ispravan; vraća se ValidationProblemDetails.</response>
        /// <response code="404">Prijava ispita nije pronađena ili identifikator nije ispravan Guid.</response>
        [HttpPatch("{id:guid}/status")]
        [ProducesResponseType(typeof(ExamRegistrationConfirmationDTO), 200)]
        [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<ExamRegistrationConfirmationDTO>> UpdateStatus(
            Guid id,
            [FromBody] ExamRegistrationStatusDTO status)
        {
            var confirmation = await _examRegistrationService.UpdateStatus(id, status);
            return confirmation is null ? NotFound() : Ok(confirmation);
        }

        /// <summary>Briše prijavu ispita.</summary>
        /// <param name="id">Identifikator prijave ispita.</param>
        /// <response code="200">Vraća potvrdu obrisane prijave ispita.</response>
        /// <response code="404">Prijava ispita nije pronađena ili identifikator nije ispravan Guid.</response>
        [HttpDelete("{id:guid}")]
        [ProducesResponseType(typeof(ExamRegistrationConfirmationDTO), 200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<ExamRegistrationConfirmationDTO>> Delete(Guid id)
        {
            var confirmation = await _examRegistrationService.Delete(id);
            return confirmation is null ? NotFound() : Ok(confirmation);
        }
    }
}
