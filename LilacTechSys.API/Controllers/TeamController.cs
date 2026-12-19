using LilacTechSys.API.DTOs;
using LilacTechSys.API.Entities;
using LilacTechSys.API.Repositories.Interfaces;
using LilacTechSys.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LilacTechSys.API.Controllers;

[ApiController]
[Route("api/v1/team")]
public class TeamController : ControllerBase
{
    private readonly IUnitOfWork _uow;

    public TeamController(IUnitOfWork uow)
    {
        _uow = uow;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<TeamMemberDto>>>> GetAll(
        [FromQuery] bool includeInactive = false,
        CancellationToken ct = default)
    {
        var showAll = includeInactive || (User.Identity?.IsAuthenticated == true);
        var items = await _uow.TeamMembers.GetOrderedAsync(showAll, ct);
        return Ok(ApiResponse<List<TeamMemberDto>>.Ok(items.Select(m => m.ToDto()).ToList()));
    }

    [Authorize]
    [HttpPost]
    public async Task<ActionResult<ApiResponse<TeamMemberDto>>> Create([FromBody] TeamMemberUpsertRequest request, CancellationToken ct)
    {
        var entity = new TeamMember
        {
            Id = Guid.NewGuid(),
            FullName = request.FullName.Trim(),
            Role = request.Role.Trim(),
            Bio = request.Bio.Trim(),
            AvatarUrl = string.IsNullOrWhiteSpace(request.AvatarUrl)
                ? "https://images.unsplash.com/photo-1560250097-0b93528c311a?auto=format&fit=crop&w=600&q=80"
                : request.AvatarUrl.Trim(),
            Department = request.Department.Trim(),
            LinkedInUrl = request.LinkedInUrl,
            TwitterUrl = request.TwitterUrl,
            GithubUrl = request.GithubUrl,
            DisplayOrder = request.DisplayOrder,
            IsActive = request.IsActive,
            CreatedAt = DateTime.UtcNow
        };

        await _uow.TeamMembers.AddAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);

        return Ok(ApiResponse<TeamMemberDto>.Ok(entity.ToDto(), "Team member added."));
    }

    [Authorize]
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ApiResponse<TeamMemberDto>>> Update(Guid id, [FromBody] TeamMemberUpsertRequest request, CancellationToken ct)
    {
        var existing = await _uow.TeamMembers.GetByIdAsync(id, ct);
        if (existing is null)
        {
            return NotFound(ApiResponse<TeamMemberDto>.Fail("Team member not found."));
        }

        existing.FullName = request.FullName.Trim();
        existing.Role = request.Role.Trim();
        existing.Bio = request.Bio.Trim();
        if (!string.IsNullOrWhiteSpace(request.AvatarUrl)) existing.AvatarUrl = request.AvatarUrl.Trim();
        existing.Department = request.Department.Trim();
        existing.LinkedInUrl = request.LinkedInUrl;
        existing.TwitterUrl = request.TwitterUrl;
        existing.GithubUrl = request.GithubUrl;
        existing.DisplayOrder = request.DisplayOrder;
        existing.IsActive = request.IsActive;
        existing.UpdatedAt = DateTime.UtcNow;

        _uow.TeamMembers.Update(existing);
        await _uow.SaveChangesAsync(ct);

        return Ok(ApiResponse<TeamMemberDto>.Ok(existing.ToDto(), "Team member updated."));
    }

    [Authorize]
    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(Guid id, CancellationToken ct)
    {
        var existing = await _uow.TeamMembers.GetByIdAsync(id, ct);
        if (existing is null)
        {
            return NotFound(ApiResponse<object>.Fail("Team member not found."));
        }

        _uow.TeamMembers.Remove(existing);
        await _uow.SaveChangesAsync(ct);

        return Ok(ApiResponse<object>.Ok(new { id }, "Team member removed."));
    }
}
