using System.ComponentModel.DataAnnotations;

namespace LilacTechSys.API.DTOs;

public class TestimonialDto
{
    public Guid Id { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public string ClientTitle { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
    public string AvatarUrl { get; set; } = string.Empty;
    public int Rating { get; set; }
    public string Content { get; set; } = string.Empty;
    public string ProjectName { get; set; } = string.Empty;
    public bool IsFeatured { get; set; }
    public int DisplayOrder { get; set; }
}

public class TestimonialUpsertRequest
{
    [Required, MaxLength(150)]
    public string ClientName { get; set; } = string.Empty;

    [Required]
    public string ClientTitle { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string CompanyName { get; set; } = string.Empty;

    public string AvatarUrl { get; set; } = string.Empty;

    [Range(1, 5)]
    public int Rating { get; set; } = 5;

    [Required]
    public string Content { get; set; } = string.Empty;

    public string ProjectName { get; set; } = string.Empty;
    public bool IsFeatured { get; set; } = true;
    public int DisplayOrder { get; set; }
}

public class TeamMemberDto
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string Bio { get; set; } = string.Empty;
    public string AvatarUrl { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string? LinkedInUrl { get; set; }
    public string? TwitterUrl { get; set; }
    public string? GithubUrl { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; }
}

public class TeamMemberUpsertRequest
{
    [Required, MaxLength(150)]
    public string FullName { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string Role { get; set; } = string.Empty;

    [Required]
    public string Bio { get; set; } = string.Empty;

    public string AvatarUrl { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Department { get; set; } = string.Empty;

    public string? LinkedInUrl { get; set; }
    public string? TwitterUrl { get; set; }
    public string? GithubUrl { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
}
