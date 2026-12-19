using LilacTechSys.API.DTOs;
using LilacTechSys.API.Entities;
using LilacTechSys.API.Repositories.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LilacTechSys.API.Controllers;

[ApiController]
[Route("api/v1/newsletter")]
public class NewsletterController : ControllerBase
{
    private readonly IUnitOfWork _uow;

    public NewsletterController(IUnitOfWork uow)
    {
        _uow = uow;
    }

    [HttpPost("subscribe")]
    public async Task<ActionResult<ApiResponse<SubscriberDto>>> Subscribe([FromBody] SubscribeRequest request, CancellationToken ct)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var existing = await _uow.Subscribers.GetByEmailAsync(normalizedEmail, ct);

        if (existing is not null)
        {
            if (!existing.IsActive)
            {
                existing.IsActive = true;
                existing.SubscribedAt = DateTime.UtcNow;
                existing.UpdatedAt = DateTime.UtcNow;
                _uow.Subscribers.Update(existing);
                await _uow.SaveChangesAsync(ct);
            }

            return Ok(ApiResponse<SubscriberDto>.Ok(new SubscriberDto
            {
                Id = existing.Id,
                Email = existing.Email,
                IsActive = existing.IsActive,
                SubscribedAt = existing.SubscribedAt
            }, "You are subscribed to LilacTechSys Tech Radar!"));
        }

        var now = DateTime.UtcNow;
        var subscriber = new Subscriber
        {
            Id = Guid.NewGuid(),
            Email = normalizedEmail,
            IsActive = true,
            SubscribedAt = now,
            CreatedAt = now
        };

        await _uow.Subscribers.AddAsync(subscriber, ct);
        await _uow.SaveChangesAsync(ct);

        return Ok(ApiResponse<SubscriberDto>.Ok(new SubscriberDto
        {
            Id = subscriber.Id,
            Email = subscriber.Email,
            IsActive = subscriber.IsActive,
            SubscribedAt = subscriber.SubscribedAt
        }, "Subscribed successfully!"));
    }

    [Authorize]
    [HttpGet("subscribers")]
    public async Task<ActionResult<ApiResponse<List<SubscriberDto>>>> GetSubscribers(CancellationToken ct)
    {
        var subs = await _uow.Subscribers.GetAllOrderedAsync(ct);
        var dtos = subs.Select(s => new SubscriberDto
        {
            Id = s.Id,
            Email = s.Email,
            IsActive = s.IsActive,
            SubscribedAt = s.SubscribedAt
        }).ToList();

        return Ok(ApiResponse<List<SubscriberDto>>.Ok(dtos));
    }
}
