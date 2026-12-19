using LilacTechSys.API.DTOs;
using LilacTechSys.API.Entities;
using LilacTechSys.API.Repositories.Interfaces;
using LilacTechSys.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LilacTechSys.API.Controllers;

[ApiController]
[Route("api/v1/services")]
public class ServicesController : ControllerBase
{
    private readonly IUnitOfWork _uow;

    public ServicesController(IUnitOfWork uow)
    {
        _uow = uow;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<ServiceDto>>>> GetAll(
        [FromQuery] bool includeInactive = false,
        CancellationToken ct = default)
    {
        var services = await _uow.Services.GetServicesOrderedAsync(includeInactive, ct);
        return Ok(ApiResponse<List<ServiceDto>>.Ok(services.Select(s => s.ToDto()).ToList()));
    }

    [HttpGet("{slug}")]
    public async Task<ActionResult<ApiResponse<ServiceDto>>> GetBySlug(string slug, CancellationToken ct)
    {
        var service = await _uow.Services.GetBySlugAsync(slug, ct);
        if (service is null)
        {
            return NotFound(ApiResponse<ServiceDto>.Fail("Service not found."));
        }
        return Ok(ApiResponse<ServiceDto>.Ok(service.ToDto()));
    }

    [Authorize]
    [HttpPost]
    public async Task<ActionResult<ApiResponse<ServiceDto>>> Create([FromBody] ServiceUpsertRequest request, CancellationToken ct)
    {
        var slug = JsonHelper.NormalizeSlug(string.IsNullOrWhiteSpace(request.Slug) ? request.Title : request.Slug);
        if (await _uow.Services.AnyAsync(s => s.Slug == slug, ct))
        {
            return BadRequest(ApiResponse<ServiceDto>.Fail($"A service with slug '{slug}' already exists."));
        }

        var entity = new Service
        {
            Id = Guid.NewGuid(),
            Title = request.Title.Trim(),
            Slug = slug,
            ShortDescription = request.ShortDescription.Trim(),
            DetailedDescription = request.DetailedDescription.Trim(),
            Icon = string.IsNullOrWhiteSpace(request.Icon) ? "Globe" : request.Icon.Trim(),
            FeaturesJson = JsonHelper.Serialize(request.Features ?? new List<string>()),
            BenefitsJson = JsonHelper.Serialize(request.Benefits ?? new List<string>()),
            TechnologiesJson = JsonHelper.Serialize(request.Technologies ?? new List<string>()),
            DisplayOrder = request.DisplayOrder,
            IsActive = request.IsActive,
            CreatedAt = DateTime.UtcNow
        };

        await _uow.Services.AddAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);

        return Ok(ApiResponse<ServiceDto>.Ok(entity.ToDto(), "Service created successfully."));
    }

    [Authorize]
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ApiResponse<ServiceDto>>> Update(Guid id, [FromBody] ServiceUpsertRequest request, CancellationToken ct)
    {
        var existing = await _uow.Services.GetByIdAsync(id, ct);
        if (existing is null)
        {
            return NotFound(ApiResponse<ServiceDto>.Fail("Service not found."));
        }

        var slug = JsonHelper.NormalizeSlug(string.IsNullOrWhiteSpace(request.Slug) ? request.Title : request.Slug);
        if (await _uow.Services.AnyAsync(s => s.Slug == slug && s.Id != id, ct))
        {
            return BadRequest(ApiResponse<ServiceDto>.Fail($"Another service already uses slug '{slug}'."));
        }

        existing.Title = request.Title.Trim();
        existing.Slug = slug;
        existing.ShortDescription = request.ShortDescription.Trim();
        existing.DetailedDescription = request.DetailedDescription.Trim();
        existing.Icon = string.IsNullOrWhiteSpace(request.Icon) ? existing.Icon : request.Icon.Trim();
        if (request.Features is not null) existing.FeaturesJson = JsonHelper.Serialize(request.Features);
        if (request.Benefits is not null) existing.BenefitsJson = JsonHelper.Serialize(request.Benefits);
        if (request.Technologies is not null) existing.TechnologiesJson = JsonHelper.Serialize(request.Technologies);
        existing.DisplayOrder = request.DisplayOrder;
        existing.IsActive = request.IsActive;
        existing.UpdatedAt = DateTime.UtcNow;

        _uow.Services.Update(existing);
        await _uow.SaveChangesAsync(ct);

        return Ok(ApiResponse<ServiceDto>.Ok(existing.ToDto(), "Service updated successfully."));
    }

    [Authorize]
    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(Guid id, CancellationToken ct)
    {
        var existing = await _uow.Services.GetByIdAsync(id, ct);
        if (existing is null)
        {
            return NotFound(ApiResponse<object>.Fail("Service not found."));
        }

        _uow.Services.Remove(existing);
        await _uow.SaveChangesAsync(ct);

        return Ok(ApiResponse<object>.Ok(new { id }, "Service deleted successfully."));
    }
}
