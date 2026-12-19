using LilacTechSys.API.DTOs;
using LilacTechSys.API.Entities;
using LilacTechSys.API.Repositories.Interfaces;
using LilacTechSys.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LilacTechSys.API.Controllers;

[ApiController]
[Route("api/v1/careers")]
public class CareersController : ControllerBase
{
    private readonly IUnitOfWork _uow;
    private readonly IWebHostEnvironment _env;

    public CareersController(IUnitOfWork uow, IWebHostEnvironment env)
    {
        _uow = uow;
        _env = env;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<JobOpeningDto>>>> GetActive(
        [FromQuery] bool includeInactive = false,
        CancellationToken ct = default)
    {
        var showAll = includeInactive || (User.Identity?.IsAuthenticated == true);
        var jobs = await _uow.Careers.GetOpeningsAsync(showAll, ct);
        return Ok(ApiResponse<List<JobOpeningDto>>.Ok(jobs.Select(j => j.ToDto()).ToList()));
    }

    [HttpGet("{slug}")]
    public async Task<ActionResult<ApiResponse<JobOpeningDto>>> GetBySlug(string slug, CancellationToken ct)
    {
        var job = await _uow.Careers.GetBySlugAsync(slug, ct);
        if (job is null)
        {
            return NotFound(ApiResponse<JobOpeningDto>.Fail("Job opening not found."));
        }
        return Ok(ApiResponse<JobOpeningDto>.Ok(job.ToDto()));
    }

    [HttpPost("{id:guid}/apply")]
    [RequestSizeLimit(6 * 1024 * 1024)]
    public async Task<ActionResult<ApiResponse<JobApplicationDto>>> Apply(
        Guid id,
        [FromForm] JobApplicationFormRequest request,
        CancellationToken ct)
    {
        var job = await _uow.Careers.GetByIdAsync(id, ct);
        if (job is null || !job.IsActive)
        {
            return NotFound(ApiResponse<JobApplicationDto>.Fail("Job opening is unavailable or closed."));
        }

        if (request.ResumeFile is null || request.ResumeFile.Length == 0)
        {
            return BadRequest(ApiResponse<JobApplicationDto>.Fail("Resume PDF file is required."));
        }

        var ext = Path.GetExtension(request.ResumeFile.FileName).ToLowerInvariant();
        if (ext != ".pdf")
        {
            return BadRequest(ApiResponse<JobApplicationDto>.Fail("Only PDF resumes (.pdf) are accepted."));
        }

        if (request.ResumeFile.Length > 5 * 1024 * 1024)
        {
            return BadRequest(ApiResponse<JobApplicationDto>.Fail("Resume file size must not exceed 5 MB."));
        }

        var resumesDir = Path.Combine(_env.ContentRootPath, "Uploads", "Resumes");
        Directory.CreateDirectory(resumesDir);

        var storedFileName = $"{Guid.NewGuid():N}_{Path.GetFileName(request.ResumeFile.FileName)}";
        var fullPath = Path.Combine(resumesDir, storedFileName);

        await using (var stream = System.IO.File.Create(fullPath))
        {
            await request.ResumeFile.CopyToAsync(stream, ct);
        }

        var application = new JobApplication
        {
            Id = Guid.NewGuid(),
            JobOpeningId = job.Id,
            ApplicantName = request.ApplicantName.Trim(),
            Email = request.Email.Trim(),
            Phone = request.Phone.Trim(),
            ResumeFileName = Path.GetFileName(request.ResumeFile.FileName),
            ResumeFilePath = storedFileName,
            CoverLetter = request.CoverLetter,
            PortfolioUrl = request.PortfolioUrl,
            Status = 0,
            CreatedAt = DateTime.UtcNow
        };

        await _uow.Careers.AddApplicationAsync(application, ct);
        await _uow.SaveChangesAsync(ct);

        application.JobOpening = job;
        return Ok(ApiResponse<JobApplicationDto>.Ok(application.ToDto(), "Application submitted successfully."));
    }

    [Authorize]
    [HttpGet("applications")]
    public async Task<ActionResult<ApiResponse<PagedResult<JobApplicationDto>>>> GetApplications(
        [FromQuery] int? pageNumber,
        [FromQuery] int? page,
        [FromQuery] int pageSize = 50,
        CancellationToken ct = default)
    {
        var currentPage = Math.Max(1, pageNumber ?? page ?? 1);
        var size = Math.Clamp(pageSize, 1, 200);

        var (items, totalCount) = await _uow.Careers.GetApplicationsPagedAsync(currentPage, size, ct);
        var result = new PagedResult<JobApplicationDto>
        {
            Items = items.Select(a => a.ToDto()).ToList(),
            TotalCount = totalCount,
            PageNumber = currentPage,
            PageSize = size
        };

        return Ok(ApiResponse<PagedResult<JobApplicationDto>>.Ok(result));
    }

    [HttpGet("applications/resume")]
    public IActionResult DownloadResume([FromQuery] string path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return BadRequest(ApiResponse<object>.Fail("Resume path is required."));
        }

        var safeName = Path.GetFileName(path);
        var resumesDir = Path.Combine(_env.ContentRootPath, "Uploads", "Resumes");
        var fullPath = Path.Combine(resumesDir, safeName);

        if (!System.IO.File.Exists(fullPath))
        {
            return NotFound(ApiResponse<object>.Fail("Resume file not found."));
        }

        var stream = System.IO.File.OpenRead(fullPath);
        return File(stream, "application/pdf", safeName);
    }

    [Authorize]
    [HttpPatch("applications/{id:guid}/status")]
    public async Task<ActionResult<ApiResponse<JobApplicationDto>>> UpdateApplicationStatus(
        Guid id,
        [FromBody] UpdateApplicationStatusRequest request,
        CancellationToken ct)
    {
        var app = await _uow.Careers.GetApplicationByIdAsync(id, ct);
        if (app is null)
        {
            return NotFound(ApiResponse<JobApplicationDto>.Fail("Application not found."));
        }

        app.Status = request.Status;
        if (request.AdminNotes is not null) app.AdminNotes = request.AdminNotes;
        app.UpdatedAt = DateTime.UtcNow;

        _uow.Careers.UpdateApplication(app);
        await _uow.SaveChangesAsync(ct);

        return Ok(ApiResponse<JobApplicationDto>.Ok(app.ToDto(), "Application status updated."));
    }

    [Authorize]
    [HttpPost]
    public async Task<ActionResult<ApiResponse<JobOpeningDto>>> CreateJob([FromBody] JobOpeningUpsertRequest request, CancellationToken ct)
    {
        var slug = JsonHelper.NormalizeSlug(string.IsNullOrWhiteSpace(request.Slug) ? request.Title : request.Slug);
        if (await _uow.Careers.AnyAsync(j => j.Slug == slug, ct))
        {
            slug = $"{slug}-{Guid.NewGuid().ToString("N")[..4]}";
        }

        var entity = new JobOpening
        {
            Id = Guid.NewGuid(),
            Title = request.Title.Trim(),
            Slug = slug,
            Department = request.Department.Trim(),
            Location = request.Location.Trim(),
            Type = request.Type.Trim(),
            ExperienceLevel = request.ExperienceLevel.Trim(),
            Description = request.Description.Trim(),
            RequirementsJson = JsonHelper.Serialize(request.Requirements ?? new List<string>()),
            ResponsibilitiesJson = JsonHelper.Serialize(request.Responsibilities ?? new List<string>()),
            BenefitsJson = JsonHelper.Serialize(request.Benefits ?? new List<string>()),
            IsActive = request.IsActive,
            Deadline = request.Deadline,
            CreatedAt = DateTime.UtcNow
        };

        await _uow.Careers.AddAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);

        return Ok(ApiResponse<JobOpeningDto>.Ok(entity.ToDto(), "Job opening created."));
    }

    [Authorize]
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ApiResponse<JobOpeningDto>>> UpdateJob(Guid id, [FromBody] JobOpeningUpsertRequest request, CancellationToken ct)
    {
        var existing = await _uow.Careers.GetByIdAsync(id, ct);
        if (existing is null)
        {
            return NotFound(ApiResponse<JobOpeningDto>.Fail("Job opening not found."));
        }

        var slug = JsonHelper.NormalizeSlug(string.IsNullOrWhiteSpace(request.Slug) ? request.Title : request.Slug);
        if (await _uow.Careers.AnyAsync(j => j.Slug == slug && j.Id != id, ct))
        {
            return BadRequest(ApiResponse<JobOpeningDto>.Fail($"Another job opening already uses slug '{slug}'."));
        }

        existing.Title = request.Title.Trim();
        existing.Slug = slug;
        existing.Department = request.Department.Trim();
        existing.Location = request.Location.Trim();
        existing.Type = request.Type.Trim();
        existing.ExperienceLevel = request.ExperienceLevel.Trim();
        existing.Description = request.Description.Trim();
        if (request.Requirements is not null) existing.RequirementsJson = JsonHelper.Serialize(request.Requirements);
        if (request.Responsibilities is not null) existing.ResponsibilitiesJson = JsonHelper.Serialize(request.Responsibilities);
        if (request.Benefits is not null) existing.BenefitsJson = JsonHelper.Serialize(request.Benefits);
        existing.IsActive = request.IsActive;
        existing.Deadline = request.Deadline;
        existing.UpdatedAt = DateTime.UtcNow;

        _uow.Careers.Update(existing);
        await _uow.SaveChangesAsync(ct);

        return Ok(ApiResponse<JobOpeningDto>.Ok(existing.ToDto(), "Job opening updated."));
    }

    [Authorize]
    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> DeleteJob(Guid id, CancellationToken ct)
    {
        var existing = await _uow.Careers.GetByIdAsync(id, ct);
        if (existing is null)
        {
            return NotFound(ApiResponse<object>.Fail("Job opening not found."));
        }

        _uow.Careers.Remove(existing);
        await _uow.SaveChangesAsync(ct);

        return Ok(ApiResponse<object>.Ok(new { id }, "Job opening deleted."));
    }
}
