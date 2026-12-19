using System.ComponentModel.DataAnnotations;

namespace LilacTechSys.API.DTOs;

public class ServiceDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string ShortDescription { get; set; } = string.Empty;
    public string DetailedDescription { get; set; } = string.Empty;
    public string Icon { get; set; } = "Globe";
    public List<string> Features { get; set; } = new();
    public List<string> Benefits { get; set; } = new();
    public List<string> Technologies { get; set; } = new();
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class ServiceUpsertRequest
{
    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required, MaxLength(200)]
    public string Slug { get; set; } = string.Empty;

    [Required]
    public string ShortDescription { get; set; } = string.Empty;

    [Required]
    public string DetailedDescription { get; set; } = string.Empty;

    [MaxLength(100)]
    public string Icon { get; set; } = "Globe";

    public List<string>? Features { get; set; }
    public List<string>? Benefits { get; set; }
    public List<string>? Technologies { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
}
