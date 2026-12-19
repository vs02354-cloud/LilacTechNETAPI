using LilacTechSys.API.DTOs;
using LilacTechSys.API.Entities;
using LilacTechSys.API.Repositories.Interfaces;
using LilacTechSys.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LilacTechSys.API.Controllers;

[ApiController]
[Route("api/v1/projects")]
public class ProjectsController : ControllerBase
{
    private readonly IUnitOfWork _uow;

    public ProjectsController(IUnitOfWork uow)
    {
        _uow = uow;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<ProjectDto>>>> GetAll(
        [FromQuery] string? category,
        [FromQuery] string? searchTerm,
        [FromQuery] int? pageNumber,
        [FromQuery] int? page,
        [FromQuery] int pageSize = 6,
        CancellationToken ct = default)
    {
        var currentPage = Math.Max(1, pageNumber ?? page ?? 1);
        var size = Math.Clamp(pageSize, 1, 100);

        var (items, totalCount) = await _uow.Projects.GetPagedAsync(category, searchTerm, currentPage, size, ct);
        var result = new PagedResult<ProjectDto>
        {
            Items = items.Select(p => p.ToDto()).ToList(),
            TotalCount = totalCount,
            PageNumber = currentPage,
            PageSize = size
        };

        return Ok(ApiResponse<PagedResult<ProjectDto>>.Ok(result));
    }

    [HttpGet("featured")]
    public async Task<ActionResult<ApiResponse<List<ProjectDto>>>> GetFeatured(CancellationToken ct)
    {
        var items = await _uow.Projects.GetFeaturedAsync(ct);
        return Ok(ApiResponse<List<ProjectDto>>.Ok(items.Select(p => p.ToDto()).ToList()));
    }

    [HttpGet("{slug}")]
    public async Task<ActionResult<ApiResponse<ProjectDto>>> GetBySlug(string slug, CancellationToken ct)
    {
        var project = await _uow.Projects.GetBySlugWithCategoryAsync(slug, ct);
        if (project is null)
        {
            return NotFound(ApiResponse<ProjectDto>.Fail("Project not found."));
        }
        return Ok(ApiResponse<ProjectDto>.Ok(project.ToDto()));
    }

    [Authorize]
    [HttpPost]
    public async Task<ActionResult<ApiResponse<ProjectDto>>> Create([FromBody] ProjectUpsertRequest request, CancellationToken ct)
    {
        var category = await _uow.Categories.GetByIdAsync(request.CategoryId, ct);
        if (category is null)
        {
            return BadRequest(ApiResponse<ProjectDto>.Fail("Invalid category selected."));
        }

        var slug = JsonHelper.NormalizeSlug(string.IsNullOrWhiteSpace(request.Slug) ? request.Title : request.Slug);
        if (await _uow.Projects.AnyAsync(p => p.Slug == slug, ct))
        {
            slug = $"{slug}-{Guid.NewGuid().ToString("N")[..4]}";
        }

        var entity = new Project
        {
            Id = Guid.NewGuid(),
            Title = request.Title.Trim(),
            Slug = slug,
            ClientName = request.ClientName.Trim(),
            Summary = request.Summary.Trim(),
            FullDescription = string.IsNullOrWhiteSpace(request.FullDescription) ? request.Summary.Trim() : request.FullDescription.Trim(),
            Challenge = request.Challenge.Trim(),
            Solution = request.Solution.Trim(),
            ResultsJson = JsonHelper.Serialize(request.Results ?? new List<ProjectResultMetricDto>()),
            ThumbnailUrl = request.ThumbnailUrl.Trim(),
            BannerUrl = string.IsNullOrWhiteSpace(request.BannerUrl) ? request.ThumbnailUrl.Trim() : request.BannerUrl.Trim(),
            GalleryJson = JsonHelper.Serialize(request.Gallery ?? new List<string>()),
            TechStackJson = JsonHelper.Serialize(request.TechStack ?? new List<string>()),
            ProjectUrl = request.ProjectUrl,
            CategoryId = request.CategoryId,
            IsFeatured = request.IsFeatured,
            DisplayOrder = request.DisplayOrder,
            CreatedAt = DateTime.UtcNow
        };

        await _uow.Projects.AddAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);

        entity.Category = category;
        return Ok(ApiResponse<ProjectDto>.Ok(entity.ToDto(), "Project created successfully."));
    }

    [Authorize]
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ApiResponse<ProjectDto>>> Update(Guid id, [FromBody] ProjectUpsertRequest request, CancellationToken ct)
    {
        var existing = await _uow.Projects.GetByIdAsync(id, ct);
        if (existing is null)
        {
            return NotFound(ApiResponse<ProjectDto>.Fail("Project not found."));
        }

        var category = await _uow.Categories.GetByIdAsync(request.CategoryId, ct);
        if (category is null)
        {
            return BadRequest(ApiResponse<ProjectDto>.Fail("Invalid category selected."));
        }

        var slug = JsonHelper.NormalizeSlug(string.IsNullOrWhiteSpace(request.Slug) ? request.Title : request.Slug);
        if (await _uow.Projects.AnyAsync(p => p.Slug == slug && p.Id != id, ct))
        {
            return BadRequest(ApiResponse<ProjectDto>.Fail($"Another project already uses slug '{slug}'."));
        }

        existing.Title = request.Title.Trim();
        existing.Slug = slug;
        existing.ClientName = request.ClientName.Trim();
        existing.Summary = request.Summary.Trim();
        if (!string.IsNullOrWhiteSpace(request.FullDescription)) existing.FullDescription = request.FullDescription.Trim();
        existing.Challenge = request.Challenge.Trim();
        existing.Solution = request.Solution.Trim();
        if (request.Results is not null) existing.ResultsJson = JsonHelper.Serialize(request.Results);
        existing.ThumbnailUrl = request.ThumbnailUrl.Trim();
        existing.BannerUrl = string.IsNullOrWhiteSpace(request.BannerUrl) ? request.ThumbnailUrl.Trim() : request.BannerUrl.Trim();
        if (request.Gallery is not null) existing.GalleryJson = JsonHelper.Serialize(request.Gallery);
        if (request.TechStack is not null) existing.TechStackJson = JsonHelper.Serialize(request.TechStack);
        existing.ProjectUrl = request.ProjectUrl;
        existing.CategoryId = request.CategoryId;
        existing.IsFeatured = request.IsFeatured;
        existing.DisplayOrder = request.DisplayOrder;
        existing.UpdatedAt = DateTime.UtcNow;

        _uow.Projects.Update(existing);
        await _uow.SaveChangesAsync(ct);

        existing.Category = category;
        return Ok(ApiResponse<ProjectDto>.Ok(existing.ToDto(), "Project updated successfully."));
    }

    [Authorize]
    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(Guid id, CancellationToken ct)
    {
        var existing = await _uow.Projects.GetByIdAsync(id, ct);
        if (existing is null)
        {
            return NotFound(ApiResponse<object>.Fail("Project not found."));
        }

        _uow.Projects.Remove(existing);
        await _uow.SaveChangesAsync(ct);

        return Ok(ApiResponse<object>.Ok(new { id }, "Project deleted successfully."));
    }
}
