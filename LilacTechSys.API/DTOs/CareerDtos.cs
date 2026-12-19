using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace LilacTechSys.API.DTOs;

public class JobOpeningDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string ExperienceLevel { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<string> Requirements { get; set; } = new();
    public List<string> Responsibilities { get; set; } = new();
    public List<string> Benefits { get; set; } = new();
    public bool IsActive { get; set; }
    public DateTime? Deadline { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class JobOpeningUpsertRequest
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

    public string ExperienceLevel { get; set; } = "Senior Level";

    [Required]
    public string Description { get; set; } = string.Empty;

    public List<string>? Requirements { get; set; }
    public List<string>? Responsibilities { get; set; }
    public List<string>? Benefits { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime? Deadline { get; set; }
}

public class JobApplicationFormRequest
{
    [Required, MaxLength(150)]
    public string ApplicantName { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(255)]
    public string Email { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string Phone { get; set; } = string.Empty;

    public string? CoverLetter { get; set; }
    public string? PortfolioUrl { get; set; }

    [Required]
    public IFormFile ResumeFile { get; set; } = default!;
}

public class JobOpeningSummaryDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
}

public class JobApplicationDto
{
    public Guid Id { get; set; }
    public Guid JobOpeningId { get; set; }
    public JobOpeningSummaryDto? JobOpening { get; set; }
    public string ApplicantName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string ResumeFileName { get; set; } = string.Empty;
    public string ResumeFilePath { get; set; } = string.Empty;
    public string? CoverLetter { get; set; }
    public string? PortfolioUrl { get; set; }
    public int Status { get; set; }
    public string? AdminNotes { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class UpdateApplicationStatusRequest
{
    public int Status { get; set; }
    public string? AdminNotes { get; set; }
}
