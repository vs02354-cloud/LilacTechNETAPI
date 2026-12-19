using System.ComponentModel.DataAnnotations;

namespace LilacTechSys.API.DTOs;

public class ProjectResultMetricDto
{
    public string Metric { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
}

public class ProjectDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string ClientName { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public string FullDescription { get; set; } = string.Empty;
    public string Challenge { get; set; } = string.Empty;
    public string Solution { get; set; } = string.Empty;
    public List<ProjectResultMetricDto> Results { get; set; } = new();
    public string ThumbnailUrl { get; set; } = string.Empty;
    public string BannerUrl { get; set; } = string.Empty;
    public List<string> Gallery { get; set; } = new();
    public List<string> TechStack { get; set; } = new();
    public string? ProjectUrl { get; set; }
    public Guid CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public bool IsFeatured { get; set; }
    public int DisplayOrder { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class ProjectUpsertRequest
{
    [Required, MaxLength(250)]
    public string Title { get; set; } = string.Empty;

    [Required, MaxLength(250)]
    public string Slug { get; set; } = string.Empty;

    [Required, MaxLength(200)]
    public string ClientName { get; set; } = string.Empty;

    [Required]
    public string Summary { get; set; } = string.Empty;

    public string? FullDescription { get; set; }

    [Required]
    public string Challenge { get; set; } = string.Empty;

    [Required]
    public string Solution { get; set; } = string.Empty;

    public List<ProjectResultMetricDto>? Results { get; set; }

    [Required]
    public string ThumbnailUrl { get; set; } = string.Empty;

    public string? BannerUrl { get; set; }
    public List<string>? Gallery { get; set; }
    public List<string>? TechStack { get; set; }
    public string? ProjectUrl { get; set; }

    [Required]
    public Guid CategoryId { get; set; }

    public bool IsFeatured { get; set; } = true;
    public int DisplayOrder { get; set; }
}
