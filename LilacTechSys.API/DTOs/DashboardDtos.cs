using System.ComponentModel.DataAnnotations;

namespace LilacTechSys.API.DTOs;

public class TodayProgressDto
{
    public int ReceivedToday { get; set; }
    public int CompletedToday { get; set; }
    public int CurrentlyPending { get; set; }
    public int InFollowUpStage { get; set; }
    public int CompletionRate { get; set; }
}

public class WeeklyTrendItemDto
{
    public string Day { get; set; } = string.Empty;
    public string Date { get; set; } = string.Empty;
    public int Received { get; set; }
    public int Completed { get; set; }
}

public class DashboardSubmissionDto
{
    public Guid Id { get; set; }
    public string Type { get; set; } = string.Empty; // "inquiry", "quote", "career"
    public string TrackingCode { get; set; } = string.Empty;
    public string ClientName { get; set; } = string.Empty;
    public string Organization { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string TitleOrService { get; set; } = string.Empty;
    public string BudgetOrScope { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string Stage { get; set; } = "Pending"; // "Pending", "FollowUp", "Completed"
    public string SpecificStatus { get; set; } = string.Empty;
    public string Priority { get; set; } = "Normal"; // "Urgent", "High", "Normal"
    public bool IsToday { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class DashboardStatsDto
{
    public TodayProgressDto TodayProgress { get; set; } = new();
    public List<WeeklyTrendItemDto> WeeklyTrend { get; set; } = new();
    public List<DashboardSubmissionDto> Submissions { get; set; } = new();
}

public class UpdateSubmissionStageRequest
{
    [Required]
    public string Stage { get; set; } = "Pending";
}
