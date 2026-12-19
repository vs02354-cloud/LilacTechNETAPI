using LilacTechSys.API.DTOs;
using LilacTechSys.API.Entities;
using LilacTechSys.API.Repositories.Interfaces;
using LilacTechSys.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LilacTechSys.API.Controllers;

[ApiController]
[Route("api/v1/quote")]
public class QuoteController : ControllerBase
{
    private readonly IUnitOfWork _uow;

    public QuoteController(IUnitOfWork uow)
    {
        _uow = uow;
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<QuoteRequestDto>>> Submit([FromBody] QuoteSubmitRequest request, CancellationToken ct)
    {
        var entity = new QuoteRequest
        {
            Id = Guid.NewGuid(),
            FullName = request.FullName.Trim(),
            Email = request.Email.Trim(),
            Phone = request.Phone?.Trim(),
            Company = request.Company?.Trim(),
            ServiceRequired = request.ServiceRequired.Trim(),
            BudgetRange = request.BudgetRange.Trim(),
            Timeline = request.Timeline.Trim(),
            ProjectDescription = request.ProjectDescription.Trim(),
            Status = 0,
            CreatedAt = DateTime.UtcNow
        };

        await _uow.Quotes.AddAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);

        return Ok(ApiResponse<QuoteRequestDto>.Ok(entity.ToDto(), "Quote request submitted successfully."));
    }

    [Authorize]
    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<QuoteRequestDto>>>> GetAll(
        [FromQuery] int? pageNumber,
        [FromQuery] int? page,
        [FromQuery] int pageSize = 50,
        CancellationToken ct = default)
    {
        var currentPage = Math.Max(1, pageNumber ?? page ?? 1);
        var size = Math.Clamp(pageSize, 1, 200);

        var (items, totalCount) = await _uow.Quotes.GetPagedAsync(currentPage, size, ct);
        return Ok(ApiResponse<PagedResult<QuoteRequestDto>>.Ok(new PagedResult<QuoteRequestDto>
        {
            Items = items.Select(q => q.ToDto()).ToList(),
            TotalCount = totalCount,
            PageNumber = currentPage,
            PageSize = size
        }));
    }

    [Authorize]
    [HttpPatch("{id:guid}/status")]
    public async Task<ActionResult<ApiResponse<QuoteRequestDto>>> UpdateStatus(
        Guid id,
        [FromBody] UpdateQuoteStatusRequest request,
        CancellationToken ct)
    {
        var existing = await _uow.Quotes.GetByIdAsync(id, ct);
        if (existing is null)
        {
            return NotFound(ApiResponse<QuoteRequestDto>.Fail("Quote request not found."));
        }

        existing.Status = request.Status;
        if (request.AdminNotes is not null) existing.AdminNotes = request.AdminNotes;
        if (request.EstimatedQuoteAmount.HasValue) existing.EstimatedQuoteAmount = request.EstimatedQuoteAmount;
        existing.UpdatedAt = DateTime.UtcNow;

        _uow.Quotes.Update(existing);
        await _uow.SaveChangesAsync(ct);

        return Ok(ApiResponse<QuoteRequestDto>.Ok(existing.ToDto(), "Quote status updated."));
    }
}
