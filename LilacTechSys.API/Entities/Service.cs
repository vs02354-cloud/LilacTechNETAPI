using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LilacTechSys.API.Entities;

[Table("Services")]
public class Service : BaseEntity
{
    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required, MaxLength(200)]
    public string Slug { get; set; } = string.Empty;

    [Required]
    public string ShortDescription { get; set; } = string.Empty;

    [Required]
    public string DetailedDescription { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Icon { get; set; } = "Globe";

    [Required]
    public string FeaturesJson { get; set; } = "[]";

    [Required]
    public string BenefitsJson { get; set; } = "[]";

    [Required]
    public string TechnologiesJson { get; set; } = "[]";

    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
}
