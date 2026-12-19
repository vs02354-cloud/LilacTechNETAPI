using System.Globalization;
using LilacTechSys.API.DTOs;
using LilacTechSys.API.Repositories.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LilacTechSys.API.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/dashboard")]
public class DashboardController : ControllerBase
{
    private readonly IUnitOfWork _uow;

    public DashboardController(IUnitOfWork uow)
    {
        _uow = uow;
    }

    [HttpGet("stats")]
    public async Task<ActionResult<ApiResponse<DashboardStatsDto>>> GetStats(CancellationToken ct)
    {
        var contacts = await _uow.Contacts.GetAllAsync(ct);
        var quotes = await _uow.Quotes.GetAllAsync(ct);
        var applications = await _uow.Careers.GetAllApplicationsWithJobAsync(ct);

        var todayUtc = DateTime.UtcNow.Date;
        var submissions = new List<DashboardSubmissionDto>();

        foreach (var c in contacts)
        {
            var stage = c.RespondedAt.HasValue
                ? "Completed"
                : (c.IsRead ? "FollowUp" : "Pending");

            submissions.Add(new DashboardSubmissionDto
            {
                Id = c.Id,
                Type = "inquiry",
                TrackingCode = $"INQ-{c.Id.ToString("N")[..6].ToUpperInvariant()}",
                ClientName = c.FullName,
                Organization = "Direct Inquiry",
                Email = c.Email,
                Phone = c.Phone,
                TitleOrService = c.Subject,
                BudgetOrScope = c.Subject,
                Message = c.Message,
                Stage = stage,
                SpecificStatus = stage == "Completed" ? "Responded" : (stage == "FollowUp" ? "In Review" : "New"),
                Priority = "Normal",
                IsToday = c.CreatedAt.Date == todayUtc,
                CreatedAt = c.CreatedAt
            });
        }

        foreach (var q in quotes)
        {
            var stage = q.Status switch
            {
                1 or 2 => "FollowUp",
                3 or 4 => "Completed",
                _ => "Pending"
            };

            var specificStatus = q.Status switch
            {
                1 => "In Review",
                2 => "Estimate Sent",
                3 => "Quoted/Won",
                4 => "Declined",
                _ => "New"
            };

            var priority = q.BudgetRange.Contains("50k", StringComparison.OrdinalIgnoreCase)
                ? "Urgent"
                : (q.Timeline.Contains("1 Month", StringComparison.OrdinalIgnoreCase) ? "High" : "Normal");

            submissions.Add(new DashboardSubmissionDto
            {
                Id = q.Id,
                Type = "quote",
                TrackingCode = $"RFQ-{q.Id.ToString("N")[..6].ToUpperInvariant()}",
                ClientName = q.FullName,
                Organization = string.IsNullOrWhiteSpace(q.Company) ? "Direct Client" : q.Company,
                Email = q.Email,
                Phone = q.Phone,
                TitleOrService = q.ServiceRequired,
                BudgetOrScope = $"{q.BudgetRange} • {q.Timeline}",
                Message = q.ProjectDescription,
                Stage = stage,
                SpecificStatus = specificStatus,
                Priority = priority,
                IsToday = q.CreatedAt.Date == todayUtc,
                CreatedAt = q.CreatedAt
            });
        }

        foreach (var a in applications)
        {
            var stage = a.Status switch
            {
                1 or 2 or 3 => "FollowUp",
                4 or 5 => "Completed",
                _ => "Pending"
            };

            var specificStatus = a.Status switch
            {
                1 => "Under Review",
                2 => "Shortlisted",
                3 => "Interviewing",
                4 => "Offer Sent",
                5 => "Rejected",
                _ => "New"
            };

            submissions.Add(new DashboardSubmissionDto
            {
                Id = a.Id,
                Type = "career",
                TrackingCode = $"JOB-{a.Id.ToString("N")[..6].ToUpperInvariant()}",
                ClientName = a.ApplicantName,
                Organization = a.JobOpening?.Department ?? "Talent Pipeline",
                Email = a.Email,
                Phone = a.Phone,
                TitleOrService = a.JobOpening?.Title ?? "Career Application",
                BudgetOrScope = a.PortfolioUrl ?? a.ResumeFileName,
                Message = a.CoverLetter ?? $"Resume: {a.ResumeFileName}",
                Stage = stage,
                SpecificStatus = specificStatus,
                Priority = "Normal",
                IsToday = a.CreatedAt.Date == todayUtc,
                CreatedAt = a.CreatedAt
            });
        }

        submissions = submissions.OrderByDescending(s => s.CreatedAt).ToList();

        var receivedToday = submissions.Count(s => s.IsToday);
        var completedToday = submissions.Count(s => s.IsToday && s.Stage == "Completed");
        var totalCompleted = submissions.Count(s => s.Stage == "Completed");
        var currentlyPending = submissions.Count(s => s.Stage == "Pending");
        var inFollowUp = submissions.Count(s => s.Stage == "FollowUp");
        var completionRate = submissions.Count == 0
            ? 0
            : (int)Math.Round((double)totalCompleted / submissions.Count * 100);

        var weeklyTrend = new List<WeeklyTrendItemDto>();
        for (var i = 6; i >= 0; i--)
        {
            var dayDate = todayUtc.AddDays(-i);
            var dayReceived = submissions.Count(s => s.CreatedAt.Date == dayDate);
            var dayCompleted = submissions.Count(s => s.CreatedAt.Date == dayDate && s.Stage == "Completed");

            weeklyTrend.Add(new WeeklyTrendItemDto
            {
                Day = dayDate.ToString("ddd", CultureInfo.InvariantCulture),
                Date = dayDate.ToString("MMM dd", CultureInfo.InvariantCulture),
                Received = dayReceived,
                Completed = dayCompleted
            });
        }

        var dto = new DashboardStatsDto
        {
            TodayProgress = new TodayProgressDto
            {
                ReceivedToday = receivedToday,
                CompletedToday = completedToday,
                CurrentlyPending = currentlyPending,
                InFollowUpStage = inFollowUp,
                CompletionRate = completionRate
            },
            WeeklyTrend = weeklyTrend,
            Submissions = submissions
        };

        return Ok(ApiResponse<DashboardStatsDto>.Ok(dto));
    }

    [HttpPatch("submissions/{type}/{id:guid}/stage")]
    public async Task<ActionResult<ApiResponse<object>>> UpdateSubmissionStage(
        string type,
        Guid id,
        [FromBody] UpdateSubmissionStageRequest request,
        CancellationToken ct)
    {
        var normalizedType = type.Trim().ToLowerInvariant();
        var normalizedStage = request.Stage.Trim();

        switch (normalizedType)
        {
            case "inquiry":
            {
                var item = await _uow.Contacts.GetByIdAsync(id, ct);
                if (item is null) return NotFound(ApiResponse<object>.Fail("Inquiry not found."));

                if (normalizedStage == "Pending")
                {
                    item.IsRead = false;
                    item.RespondedAt = null;
                }
                else if (normalizedStage == "FollowUp")
                {
                    item.IsRead = true;
                    item.RespondedAt = null;
                }
                else if (normalizedStage == "Completed")
                {
                    item.IsRead = true;
                    item.RespondedAt ??= DateTime.UtcNow;
                }
                item.UpdatedAt = DateTime.UtcNow;
                _uow.Contacts.Update(item);
                break;
            }
            case "quote":
            {
                var item = await _uow.Quotes.GetByIdAsync(id, ct);
                if (item is null) return NotFound(ApiResponse<object>.Fail("Quote request not found."));

                item.Status = normalizedStage switch
                {
                    "Pending" => 0,
                    "FollowUp" => 1,
                    "Completed" => 3,
                    _ => item.Status
                };
                item.UpdatedAt = DateTime.UtcNow;
                _uow.Quotes.Update(item);
                break;
            }
            case "career":
            {
                var item = await _uow.Careers.GetApplicationByIdAsync(id, ct);
                if (item is null) return NotFound(ApiResponse<object>.Fail("Job application not found."));

                item.Status = normalizedStage switch
                {
                    "Pending" => 0,
                    "FollowUp" => 1,
                    "Completed" => 4,
                    _ => item.Status
                };
                item.UpdatedAt = DateTime.UtcNow;
                _uow.Careers.UpdateApplication(item);
                break;
            }
            default:
                return BadRequest(ApiResponse<object>.Fail($"Unsupported submission type '{type}'."));
        }

        await _uow.SaveChangesAsync(ct);
        return Ok(ApiResponse<object>.Ok(new { id, type = normalizedType, stage = normalizedStage }, "Stage updated successfully."));
    }
}
