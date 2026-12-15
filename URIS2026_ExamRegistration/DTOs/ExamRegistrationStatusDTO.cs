using System.ComponentModel.DataAnnotations;

namespace URIS2026_ExamRegistration.DTOs;

public class ExamRegistrationStatusDTO
{
    [Required]
    [StringLength(50)]
    public required string Status { get; init; }
}
