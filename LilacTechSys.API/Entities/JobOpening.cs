using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LilacTechSys.API.Entities;

[Table("JobOpenings")]
public class JobOpening : BaseEntity
{
    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required, MaxLength(200)]
    public string Slug { get; set; } = string.Empty;

    [Required]
    public string Department { get; set; } = string.Empty;

    [Required]
    public string Location { get; set; } = string.Empty;

    [Required]
    public string Type { get; set; } = "Full-time";

    [Required]
    public string ExperienceLevel { get; set; } = "Senior Level";

    [Required]
    public string Description { get; set; } = string.Empty;

    [Required]
    public string RequirementsJson { get; set; } = "[]";

    [Required]
    public string ResponsibilitiesJson { get; set; } = "[]";

    [Required]
    public string BenefitsJson { get; set; } = "[]";

    public bool IsActive { get; set; } = true;
    public DateTime? Deadline { get; set; }

    public ICollection<JobApplication> Applications { get; set; } = new List<JobApplication>();
}
