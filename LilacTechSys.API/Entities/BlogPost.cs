using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LilacTechSys.API.Entities;

[Table("BlogPosts")]
public class BlogPost : BaseEntity
{
    [Required, MaxLength(300)]
    public string Title { get; set; } = string.Empty;

    [Required, MaxLength(300)]
    public string Slug { get; set; } = string.Empty;

    [Required]
    public string Excerpt { get; set; } = string.Empty;

    [Required]
    public string ContentHtml { get; set; } = string.Empty;

    [Required]
    public string CoverImageUrl { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string AuthorName { get; set; } = string.Empty;

    [Required]
    public string AuthorRole { get; set; } = string.Empty;

    public string? AuthorAvatarUrl { get; set; }

    public Guid CategoryId { get; set; }
    public Category? Category { get; set; }

    [Required]
    public string TagsJson { get; set; } = "[]";

    public int ReadTimeMinutes { get; set; } = 5;
    public int ViewCount { get; set; }
    public bool IsPublished { get; set; }
    public DateTime? PublishedAt { get; set; }
}
