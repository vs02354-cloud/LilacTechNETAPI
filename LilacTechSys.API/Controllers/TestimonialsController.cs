using LilacTechSys.API.DTOs;
using LilacTechSys.API.Entities;
using LilacTechSys.API.Repositories.Interfaces;
using LilacTechSys.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LilacTechSys.API.Controllers;

[ApiController]
[Route("api/v1/testimonials")]
public class TestimonialsController : ControllerBase
{
    private readonly IUnitOfWork _uow;

    public TestimonialsController(IUnitOfWork uow)
    {
        _uow = uow;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<TestimonialDto>>>> GetAll(
        [FromQuery] bool featuredOnly = false,
        CancellationToken ct = default)
    {
        var items = await _uow.Testimonials.GetOrderedAsync(featuredOnly, ct);
        return Ok(ApiResponse<List<TestimonialDto>>.Ok(items.Select(t => t.ToDto()).ToList()));
    }

    [Authorize]
    [HttpPost]
    public async Task<ActionResult<ApiResponse<TestimonialDto>>> Create([FromBody] TestimonialUpsertRequest request, CancellationToken ct)
    {
        var entity = new Testimonial
        {
            Id = Guid.NewGuid(),
            ClientName = request.ClientName.Trim(),
            ClientTitle = request.ClientTitle.Trim(),
            CompanyName = request.CompanyName.Trim(),
            AvatarUrl = string.IsNullOrWhiteSpace(request.AvatarUrl)
                ? "https://images.unsplash.com/photo-1472099645785-5658abf4ff4e?auto=format&fit=crop&w=300&q=80"
                : request.AvatarUrl.Trim(),
            Rating = Math.Clamp(request.Rating, 1, 5),
            Content = request.Content.Trim(),
            ProjectName = string.IsNullOrWhiteSpace(request.ProjectName) ? "Enterprise Delivery" : request.ProjectName.Trim(),
            IsFeatured = request.IsFeatured,
            DisplayOrder = request.DisplayOrder,
            CreatedAt = DateTime.UtcNow
        };

        await _uow.Testimonials.AddAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);

        return Ok(ApiResponse<TestimonialDto>.Ok(entity.ToDto(), "Testimonial created."));
    }

    [Authorize]
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ApiResponse<TestimonialDto>>> Update(Guid id, [FromBody] TestimonialUpsertRequest request, CancellationToken ct)
    {
        var existing = await _uow.Testimonials.GetByIdAsync(id, ct);
        if (existing is null)
        {
            return NotFound(ApiResponse<TestimonialDto>.Fail("Testimonial not found."));
        }

        existing.ClientName = request.ClientName.Trim();
        existing.ClientTitle = request.ClientTitle.Trim();
        existing.CompanyName = request.CompanyName.Trim();
        if (!string.IsNullOrWhiteSpace(request.AvatarUrl)) existing.AvatarUrl = request.AvatarUrl.Trim();
        existing.Rating = Math.Clamp(request.Rating, 1, 5);
        existing.Content = request.Content.Trim();
        existing.ProjectName = string.IsNullOrWhiteSpace(request.ProjectName) ? existing.ProjectName : request.ProjectName.Trim();
        existing.IsFeatured = request.IsFeatured;
        existing.DisplayOrder = request.DisplayOrder;
        existing.UpdatedAt = DateTime.UtcNow;

        _uow.Testimonials.Update(existing);
        await _uow.SaveChangesAsync(ct);

        return Ok(ApiResponse<TestimonialDto>.Ok(existing.ToDto(), "Testimonial updated."));
    }

    [Authorize]
    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(Guid id, CancellationToken ct)
    {
        var existing = await _uow.Testimonials.GetByIdAsync(id, ct);
        if (existing is null)
        {
            return NotFound(ApiResponse<object>.Fail("Testimonial not found."));
        }

        _uow.Testimonials.Remove(existing);
        await _uow.SaveChangesAsync(ct);

        return Ok(ApiResponse<object>.Ok(new { id }, "Testimonial deleted."));
    }
}
