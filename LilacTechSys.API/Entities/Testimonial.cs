using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LilacTechSys.API.Entities;

[Table("Testimonials")]
public class Testimonial : BaseEntity
{
    [Required, MaxLength(150)]
    public string ClientName { get; set; } = string.Empty;

    [Required]
    public string ClientTitle { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string CompanyName { get; set; } = string.Empty;

    [Required]
    public string AvatarUrl { get; set; } = string.Empty;

    public int Rating { get; set; } = 5;

    [Required]
    public string Content { get; set; } = string.Empty;

    [Required]
    public string ProjectName { get; set; } = string.Empty;

    public bool IsFeatured { get; set; } = true;
    public int DisplayOrder { get; set; }
}
