using LilacTechSys.API.DTOs;
using LilacTechSys.API.Repositories.Interfaces;
using LilacTechSys.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace LilacTechSys.API.Controllers;

[ApiController]
[Route("api/v1/homepage")]
public class HomepageController : ControllerBase
{
    private readonly IUnitOfWork _uow;

    public HomepageController(IUnitOfWork uow)
    {
        _uow = uow;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<HomepageOverviewDto>>> GetOverview(CancellationToken ct)
    {
        var services = await _uow.Services.GetServicesOrderedAsync(includeInactive: false, ct);
        var featuredProjects = await _uow.Projects.GetFeaturedAsync(ct);
        var recentBlogs = await _uow.BlogPosts.GetRecentPublishedAsync(3, ct);
        var testimonials = await _uow.Testimonials.GetOrderedAsync(featuredOnly: true, ct);
        var teamMembers = await _uow.TeamMembers.GetOrderedAsync(includeInactive: false, ct);

        var totalProjects = await _uow.Projects.CountAsync(ct: ct);
        var totalServices = services.Count;
        var totalTeam = teamMembers.Count;

        var overview = new HomepageOverviewDto
        {
            Services = services.Select(s => s.ToDto()).ToList(),
            FeaturedProjects = featuredProjects.Select(p => p.ToDto()).ToList(),
            RecentBlogs = recentBlogs.Select(b => b.ToDto()).ToList(),
            Testimonials = testimonials.Select(t => t.ToDto()).ToList(),
            TeamMembers = teamMembers.Select(m => m.ToDto()).ToList(),
            Stats = new List<HomepageStatDto>
            {
                new() { Value = totalProjects > 0 ? $"{totalProjects * 30}+" : "120+", Label = "Enterprise Projects Delivered" },
                new() { Value = $"{totalServices} Core", Label = "Specialized IT Practices" },
                new() { Value = "99.99%", Label = "Cloud Infrastructure SLA" },
                new() { Value = totalTeam > 0 ? $"{totalTeam * 10}+" : "45+", Label = "Senior Engineers & Architects" }
            }
        };

        return Ok(ApiResponse<HomepageOverviewDto>.Ok(overview));
    }
}
