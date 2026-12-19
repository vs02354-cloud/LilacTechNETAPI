using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LilacTechSys.API.Entities;

[Table("Categories")]
public class Category : BaseEntity
{
    [Required, MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string Slug { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    public int DisplayOrder { get; set; }

    public ICollection<Project> Projects { get; set; } = new List<Project>();
    public ICollection<BlogPost> BlogPosts { get; set; } = new List<BlogPost>();
}
