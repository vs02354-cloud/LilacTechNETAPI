using LilacTechSys.API.DTOs;
using LilacTechSys.API.Entities;
using LilacTechSys.API.Repositories.Interfaces;
using LilacTechSys.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LilacTechSys.API.Controllers;

[ApiController]
[Route("api/v1/blog")]
public class BlogController : ControllerBase
{
    private readonly IUnitOfWork _uow;

    public BlogController(IUnitOfWork uow)
    {
        _uow = uow;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<BlogPostDto>>>> GetAll(
        [FromQuery] string? category,
        [FromQuery] string? searchTerm,
        [FromQuery] int? pageNumber,
        [FromQuery] int? page,
        [FromQuery] int pageSize = 6,
        [FromQuery] bool includeUnpublished = false,
        CancellationToken ct = default)
    {
        var currentPage = Math.Max(1, pageNumber ?? page ?? 1);
        var size = Math.Clamp(pageSize, 1, 100);
        var showDrafts = includeUnpublished || (User.Identity?.IsAuthenticated == true);

        var (items, totalCount) = await _uow.BlogPosts.GetPagedAsync(category, searchTerm, currentPage, size, showDrafts, ct);

        var result = new PagedResult<BlogPostDto>
        {
            Items = items.Select(b => b.ToDto()).ToList(),
            TotalCount = totalCount,
            PageNumber = currentPage,
            PageSize = size
        };

        return Ok(ApiResponse<PagedResult<BlogPostDto>>.Ok(result));
    }

    [HttpGet("recent")]
    public async Task<ActionResult<ApiResponse<List<BlogPostDto>>>> GetRecent([FromQuery] int count = 3, CancellationToken ct = default)
    {
        var posts = await _uow.BlogPosts.GetRecentPublishedAsync(Math.Clamp(count, 1, 20), ct);
        return Ok(ApiResponse<List<BlogPostDto>>.Ok(posts.Select(b => b.ToDto()).ToList()));
    }

    [HttpGet("categories")]
    public async Task<ActionResult<ApiResponse<List<CategoryDto>>>> GetCategories(CancellationToken ct)
    {
        var categories = await _uow.Categories.GetAllOrderedAsync(ct);
        return Ok(ApiResponse<List<CategoryDto>>.Ok(categories.Select(c => c.ToDto()).ToList()));
    }

    [Authorize]
    [HttpPost("categories")]
    public async Task<ActionResult<ApiResponse<CategoryDto>>> CreateCategory([FromBody] CategoryUpsertRequest request, CancellationToken ct)
    {
        var slug = JsonHelper.NormalizeSlug(string.IsNullOrWhiteSpace(request.Slug) ? request.Name : request.Slug);
        if (await _uow.Categories.AnyAsync(c => c.Slug == slug, ct))
        {
            return BadRequest(ApiResponse<CategoryDto>.Fail($"Category slug '{slug}' already exists."));
        }

        var category = new Category
        {
            Id = Guid.NewGuid(),
            Name = request.Name.Trim(),
            Slug = slug,
            Description = request.Description.Trim(),
            DisplayOrder = request.DisplayOrder,
            CreatedAt = DateTime.UtcNow
        };

        await _uow.Categories.AddAsync(category, ct);
        await _uow.SaveChangesAsync(ct);

        return Ok(ApiResponse<CategoryDto>.Ok(category.ToDto(), "Category created."));
    }

    [HttpGet("{slug}")]
    public async Task<ActionResult<ApiResponse<BlogPostDto>>> GetBySlug(string slug, CancellationToken ct)
    {
        var post = await _uow.BlogPosts.GetBySlugWithCategoryAsync(slug, ct);
        if (post is null || (!post.IsPublished && User.Identity?.IsAuthenticated != true))
        {
            return NotFound(ApiResponse<BlogPostDto>.Fail("Article not found."));
        }

        post.ViewCount += 1;
        _uow.BlogPosts.Update(post);
        await _uow.SaveChangesAsync(ct);

        var related = await _uow.BlogPosts.GetRelatedPublishedAsync(post.CategoryId, post.Id, 3, ct);
        var relatedDtos = related.Select(r => r.ToDto()).ToList();

        return Ok(ApiResponse<BlogPostDto>.Ok(post.ToDto(relatedDtos)));
    }

    [Authorize]
    [HttpPost]
    public async Task<ActionResult<ApiResponse<BlogPostDto>>> Create([FromBody] BlogPostUpsertRequest request, CancellationToken ct)
    {
        var category = await _uow.Categories.GetByIdAsync(request.CategoryId, ct);
        if (category is null)
        {
            return BadRequest(ApiResponse<BlogPostDto>.Fail("Invalid category selected."));
        }

        var slug = JsonHelper.NormalizeSlug(string.IsNullOrWhiteSpace(request.Slug) ? request.Title : request.Slug);
        if (await _uow.BlogPosts.AnyAsync(b => b.Slug == slug, ct))
        {
            slug = $"{slug}-{Guid.NewGuid().ToString("N")[..4]}";
        }

        var html = !string.IsNullOrWhiteSpace(request.ContentHtml)
            ? request.ContentHtml
            : (request.Content ?? string.Empty);
        var readMinutes = request.ReadTimeMinutes ?? request.EstimatedReadMinutes ?? 5;

        var entity = new BlogPost
        {
            Id = Guid.NewGuid(),
            Title = request.Title.Trim(),
            Slug = slug,
            Excerpt = request.Excerpt.Trim(),
            ContentHtml = html,
            CoverImageUrl = string.IsNullOrWhiteSpace(request.CoverImageUrl)
                ? "https://images.unsplash.com/photo-1451187580459-43490279c0fa?q=80&w=1000&auto=format&fit=crop"
                : request.CoverImageUrl.Trim(),
            AuthorName = request.AuthorName.Trim(),
            AuthorRole = string.IsNullOrWhiteSpace(request.AuthorRole) ? "Solutions Architect" : request.AuthorRole.Trim(),
            AuthorAvatarUrl = request.AuthorAvatarUrl,
            CategoryId = request.CategoryId,
            TagsJson = JsonHelper.Serialize(request.Tags ?? new List<string>()),
            ReadTimeMinutes = Math.Max(1, readMinutes),
            ViewCount = 0,
            IsPublished = request.IsPublished,
            PublishedAt = request.IsPublished ? DateTime.UtcNow : null,
            CreatedAt = DateTime.UtcNow
        };

        await _uow.BlogPosts.AddAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);

        entity.Category = category;
        return Ok(ApiResponse<BlogPostDto>.Ok(entity.ToDto(), "Article created successfully."));
    }

    [Authorize]
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ApiResponse<BlogPostDto>>> Update(Guid id, [FromBody] BlogPostUpsertRequest request, CancellationToken ct)
    {
        var existing = await _uow.BlogPosts.GetByIdAsync(id, ct);
        if (existing is null)
        {
            return NotFound(ApiResponse<BlogPostDto>.Fail("Article not found."));
        }

        var category = await _uow.Categories.GetByIdAsync(request.CategoryId, ct);
        if (category is null)
        {
            return BadRequest(ApiResponse<BlogPostDto>.Fail("Invalid category selected."));
        }

        var slug = JsonHelper.NormalizeSlug(string.IsNullOrWhiteSpace(request.Slug) ? request.Title : request.Slug);
        if (await _uow.BlogPosts.AnyAsync(b => b.Slug == slug && b.Id != id, ct))
        {
            return BadRequest(ApiResponse<BlogPostDto>.Fail($"Another article already uses slug '{slug}'."));
        }

        var html = !string.IsNullOrWhiteSpace(request.ContentHtml)
            ? request.ContentHtml
            : (request.Content ?? existing.ContentHtml);
        var readMinutes = request.ReadTimeMinutes ?? request.EstimatedReadMinutes ?? existing.ReadTimeMinutes;

        existing.Title = request.Title.Trim();
        existing.Slug = slug;
        existing.Excerpt = request.Excerpt.Trim();
        existing.ContentHtml = html;
        if (!string.IsNullOrWhiteSpace(request.CoverImageUrl)) existing.CoverImageUrl = request.CoverImageUrl.Trim();
        existing.AuthorName = request.AuthorName.Trim();
        existing.AuthorRole = string.IsNullOrWhiteSpace(request.AuthorRole) ? existing.AuthorRole : request.AuthorRole.Trim();
        existing.AuthorAvatarUrl = request.AuthorAvatarUrl;
        existing.CategoryId = request.CategoryId;
        if (request.Tags is not null) existing.TagsJson = JsonHelper.Serialize(request.Tags);
        existing.ReadTimeMinutes = Math.Max(1, readMinutes);
        if (!existing.IsPublished && request.IsPublished && existing.PublishedAt is null)
        {
            existing.PublishedAt = DateTime.UtcNow;
        }
        existing.IsPublished = request.IsPublished;
        existing.UpdatedAt = DateTime.UtcNow;

        _uow.BlogPosts.Update(existing);
        await _uow.SaveChangesAsync(ct);

        existing.Category = category;
        return Ok(ApiResponse<BlogPostDto>.Ok(existing.ToDto(), "Article updated successfully."));
    }

    [Authorize]
    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(Guid id, CancellationToken ct)
    {
        var existing = await _uow.BlogPosts.GetByIdAsync(id, ct);
        if (existing is null)
        {
            return NotFound(ApiResponse<object>.Fail("Article not found."));
        }

        _uow.BlogPosts.Remove(existing);
        await _uow.SaveChangesAsync(ct);

        return Ok(ApiResponse<object>.Ok(new { id }, "Article deleted successfully."));
    }
}
