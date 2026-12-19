using LilacTechSys.API.DTOs;
using LilacTechSys.API.Entities;
using LilacTechSys.API.Repositories.Interfaces;
using LilacTechSys.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LilacTechSys.API.Controllers;

[ApiController]
[Route("api/v1/contact")]
public class ContactController : ControllerBase
{
    private readonly IUnitOfWork _uow;

    public ContactController(IUnitOfWork uow)
    {
        _uow = uow;
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<ContactMessageDto>>> Submit([FromBody] ContactSubmitRequest request, CancellationToken ct)
    {
        var entity = new ContactMessage
        {
            Id = Guid.NewGuid(),
            FullName = request.FullName.Trim(),
            Email = request.Email.Trim(),
            Phone = request.Phone?.Trim(),
            Subject = request.Subject.Trim(),
            Message = request.Message.Trim(),
            IsRead = false,
            CreatedAt = DateTime.UtcNow
        };

        await _uow.Contacts.AddAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);

        return Ok(ApiResponse<ContactMessageDto>.Ok(
            entity.ToDto(),
            "Thank you for reaching out! Our solutions team will review your inquiry and respond within 24 hours."));
    }

    [Authorize]
    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<ContactMessageDto>>>> GetAll(
        [FromQuery] int? pageNumber,
        [FromQuery] int? page,
        [FromQuery] int pageSize = 50,
        CancellationToken ct = default)
    {
        var currentPage = Math.Max(1, pageNumber ?? page ?? 1);
        var size = Math.Clamp(pageSize, 1, 200);

        var (items, totalCount) = await _uow.Contacts.GetPagedAsync(currentPage, size, ct);
        return Ok(ApiResponse<PagedResult<ContactMessageDto>>.Ok(new PagedResult<ContactMessageDto>
        {
            Items = items.Select(c => c.ToDto()).ToList(),
            TotalCount = totalCount,
            PageNumber = currentPage,
            PageSize = size
        }));
    }

    [Authorize]
    [HttpPatch("{id:guid}/read")]
    public async Task<ActionResult<ApiResponse<ContactMessageDto>>> MarkRead(Guid id, CancellationToken ct)
    {
        var existing = await _uow.Contacts.GetByIdAsync(id, ct);
        if (existing is null)
        {
            return NotFound(ApiResponse<ContactMessageDto>.Fail("Contact inquiry not found."));
        }

        existing.IsRead = true;
        existing.UpdatedAt = DateTime.UtcNow;

        _uow.Contacts.Update(existing);
        await _uow.SaveChangesAsync(ct);

        return Ok(ApiResponse<ContactMessageDto>.Ok(existing.ToDto(), "Marked as read."));
    }
}
