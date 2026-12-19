using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LilacTechSys.API.Entities;

[Table("Projects")]
public class Project : BaseEntity
{
    [Required, MaxLength(250)]
    public string Title { get; set; } = string.Empty;

    [Required, MaxLength(250)]
    public string Slug { get; set; } = string.Empty;

    [Required, MaxLength(200)]
    public string ClientName { get; set; } = string.Empty;

    [Required]
    public string Summary { get; set; } = string.Empty;

    [Required]
    public string FullDescription { get; set; } = string.Empty;

    [Required]
    public string Challenge { get; set; } = string.Empty;

    [Required]
    public string Solution { get; set; } = string.Empty;

    [Required]
    public string ResultsJson { get; set; } = "[]";

    [Required]
    public string ThumbnailUrl { get; set; } = string.Empty;

    [Required]
    public string BannerUrl { get; set; } = string.Empty;

    [Required]
    public string GalleryJson { get; set; } = "[]";

    [Required]
    public string TechStackJson { get; set; } = "[]";

    public string? ProjectUrl { get; set; }

    public Guid CategoryId { get; set; }
    public Category? Category { get; set; }

    public bool IsFeatured { get; set; }
    public int DisplayOrder { get; set; }
}
