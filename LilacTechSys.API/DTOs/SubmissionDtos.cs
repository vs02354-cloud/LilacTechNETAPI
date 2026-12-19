using System.ComponentModel.DataAnnotations;

namespace LilacTechSys.API.DTOs;

public class ContactSubmitRequest
{
    [Required, MaxLength(150)]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(255)]
    public string Email { get; set; } = string.Empty;

    [MaxLength(50)]
    public string? Phone { get; set; }

    [Required, MaxLength(250)]
    public string Subject { get; set; } = string.Empty;

    [Required]
    public string Message { get; set; } = string.Empty;
}

public class ContactMessageDto
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public bool IsRead { get; set; }
    public DateTime? RespondedAt { get; set; }
    public string? ResponseNotes { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class QuoteSubmitRequest
{
    [Required, MaxLength(150)]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(255)]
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
}

public class QuoteRequestDto
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Company { get; set; }
    public string ServiceRequired { get; set; } = string.Empty;
    public string BudgetRange { get; set; } = string.Empty;
    public string Timeline { get; set; } = string.Empty;
    public string ProjectDescription { get; set; } = string.Empty;

    // Aliases used in AdminSubmissions.jsx
    public string? CompanyName => Company;
    public string ServicesNeeded => ServiceRequired;
    public string EstimatedBudget => BudgetRange;
    public string TargetTimeline => Timeline;
    public string ProjectScope => ProjectDescription;

    public int Status { get; set; }
    public string? AdminNotes { get; set; }
    public decimal? EstimatedQuoteAmount { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class UpdateQuoteStatusRequest
{
    public int Status { get; set; }
    public string? AdminNotes { get; set; }
    public decimal? EstimatedQuoteAmount { get; set; }
}

public class SubscribeRequest
{
    [Required, EmailAddress, MaxLength(255)]
    public string Email { get; set; } = string.Empty;
}

public class SubscriberDto
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime SubscribedAt { get; set; }
}
