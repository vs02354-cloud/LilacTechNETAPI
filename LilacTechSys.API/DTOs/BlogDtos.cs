using System.ComponentModel.DataAnnotations;

namespace LilacTechSys.API.DTOs;

public class CategoryDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int DisplayOrder { get; set; }
}

public class CategoryUpsertRequest
{
    [Required, MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string Slug { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;
    public int DisplayOrder { get; set; }
}

public class BlogPostDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Excerpt { get; set; } = string.Empty;
    public string ContentHtml { get; set; } = string.Empty;
    // Alias expected by AdminBlogs.jsx editor
    public string Content => ContentHtml;
    public string CoverImageUrl { get; set; } = string.Empty;
    public string AuthorName { get; set; } = string.Empty;
    public string AuthorRole { get; set; } = string.Empty;
    public string? AuthorAvatarUrl { get; set; }
    public Guid CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public CategoryDto? Category { get; set; }
    public List<string> Tags { get; set; } = new();
    public int ReadTimeMinutes { get; set; }
    // Alias expected by AdminBlogs.jsx
    public int EstimatedReadMinutes => ReadTimeMinutes;
    public int ViewCount { get; set; }
    public bool IsPublished { get; set; }
    public DateTime? PublishedAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<BlogPostDto>? RelatedPosts { get; set; }
}

public class BlogPostUpsertRequest
{
    [Required, MaxLength(300)]
    public string Title { get; set; } = string.Empty;

    [Required, MaxLength(300)]
    public string Slug { get; set; } = string.Empty;

    [Required]
    public string Excerpt { get; set; } = string.Empty;

    public string? ContentHtml { get; set; }
    public string? Content { get; set; }
    public string CoverImageUrl { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string AuthorName { get; set; } = string.Empty;

    public string AuthorRole { get; set; } = string.Empty;
    public string? AuthorAvatarUrl { get; set; }

    [Required]
    public Guid CategoryId { get; set; }

    public List<string>? Tags { get; set; }
    public int? ReadTimeMinutes { get; set; }
    public int? EstimatedReadMinutes { get; set; }
    public bool IsPublished { get; set; } = true;
}
