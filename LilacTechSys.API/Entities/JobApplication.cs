using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LilacTechSys.API.Entities;

[Table("JobApplications")]
public class JobApplication : BaseEntity
{
    public Guid JobOpeningId { get; set; }
    public JobOpening? JobOpening { get; set; }

    [Required, MaxLength(150)]
    public string ApplicantName { get; set; } = string.Empty;

    [Required, MaxLength(255)]
    public string Email { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string Phone { get; set; } = string.Empty;

    [Required]
    public string ResumeFileName { get; set; } = string.Empty;

    [Required, MaxLength(500)]
    public string ResumeFilePath { get; set; } = string.Empty;

    public string? CoverLetter { get; set; }
    public string? PortfolioUrl { get; set; }
    public int Status { get; set; } // 0: Pending, 1: UnderReview, 2: Shortlisted, 3: Interviewing, 4: Offered, 5: Rejected
    public string? AdminNotes { get; set; }
}
