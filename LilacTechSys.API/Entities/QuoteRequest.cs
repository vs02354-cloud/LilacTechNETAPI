using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LilacTechSys.API.Entities;

[Table("QuoteRequests")]
public class QuoteRequest : BaseEntity
{
    [Required, MaxLength(150)]
    public string FullName { get; set; } = string.Empty;

    [Required, MaxLength(255)]
    public string Email { get; set; } = string.Empty;

    [MaxLength(50)]
    public string? Phone { get; set; }

    [MaxLength(150)]
    public string? Company { get; set; }

    [Required]
    public string ServiceRequired { get; set; } = string.Empty;

    [Required]
    public string BudgetRange { get; set; } = string.Empty;

    [Required]
    public string Timeline { get; set; } = string.Empty;

    [Required]
    public string ProjectDescription { get; set; } = string.Empty;

    public int Status { get; set; } // 0: Pending, 1: InReview, 2: Quoted, 3: Accepted, 4: Declined
    public string? AdminNotes { get; set; }
    public decimal? EstimatedQuoteAmount { get; set; }
}
