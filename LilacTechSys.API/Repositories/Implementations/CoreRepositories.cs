using LilacTechSys.API.Data;
using LilacTechSys.API.Entities;
using LilacTechSys.API.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LilacTechSys.API.Repositories.Implementations;

public class AdminUserRepository : GenericRepository<AdminUser>, IAdminUserRepository
{
    public AdminUserRepository(AppDbContext context) : base(context) { }

    public async Task<AdminUser?> GetByUsernameOrEmailAsync(string usernameOrEmail, CancellationToken ct = default)
    {
        var normalized = usernameOrEmail.Trim().ToLower();
        return await _dbSet.FirstOrDefaultAsync(
            u => u.Username.ToLower() == normalized || u.Email.ToLower() == normalized, ct);
    }

    public async Task<AdminUser?> GetByRefreshTokenAsync(string refreshToken, CancellationToken ct = default)
        => await _dbSet.FirstOrDefaultAsync(u => u.RefreshToken == refreshToken, ct);
}

public class ServiceRepository : GenericRepository<Service>, IServiceRepository
{
    public ServiceRepository(AppDbContext context) : base(context) { }

    public async Task<IReadOnlyList<Service>> GetServicesOrderedAsync(bool includeInactive, CancellationToken ct = default)
    {
        var query = _dbSet.AsNoTracking();
        if (!includeInactive)
        {
            query = query.Where(s => s.IsActive);
        }
        return await query.OrderBy(s => s.DisplayOrder).ThenBy(s => s.Title).ToListAsync(ct);
    }

    public async Task<Service?> GetBySlugAsync(string slug, CancellationToken ct = default)
        => await _dbSet.AsNoTracking().FirstOrDefaultAsync(s => s.Slug == slug, ct);
}

public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
{
    public CategoryRepository(AppDbContext context) : base(context) { }

    public async Task<IReadOnlyList<Category>> GetAllOrderedAsync(CancellationToken ct = default)
        => await _dbSet.AsNoTracking().OrderBy(c => c.DisplayOrder).ThenBy(c => c.Name).ToListAsync(ct);

    public async Task<Category?> GetBySlugAsync(string slug, CancellationToken ct = default)
        => await _dbSet.AsNoTracking().FirstOrDefaultAsync(c => c.Slug == slug, ct);
}

public class ProjectRepository : GenericRepository<Project>, IProjectRepository
{
    public ProjectRepository(AppDbContext context) : base(context) { }

    public async Task<(IReadOnlyList<Project> Items, int TotalCount)> GetPagedAsync(
        string? categorySlug,
        string? searchTerm,
        int pageNumber,
        int pageSize,
        CancellationToken ct = default)
    {
        var query = _dbSet.AsNoTracking().Include(p => p.Category).AsQueryable();

        if (!string.IsNullOrWhiteSpace(categorySlug))
        {
            var slug = categorySlug.Trim().ToLower();
            query = query.Where(p => p.Category != null && p.Category.Slug.ToLower() == slug);
        }

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim().ToLower();
            query = query.Where(p =>
                p.Title.ToLower().Contains(term) ||
                p.ClientName.ToLower().Contains(term) ||
                p.Summary.ToLower().Contains(term) ||
                p.TechStackJson.ToLower().Contains(term));
        }

        var totalCount = await query.CountAsync(ct);
        var items = await query
            .OrderBy(p => p.DisplayOrder)
            .ThenByDescending(p => p.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return (items, totalCount);
    }

    public async Task<IReadOnlyList<Project>> GetFeaturedAsync(CancellationToken ct = default)
        => await _dbSet.AsNoTracking()
            .Include(p => p.Category)
            .Where(p => p.IsFeatured)
            .OrderBy(p => p.DisplayOrder)
            .ThenByDescending(p => p.CreatedAt)
            .ToListAsync(ct);

    public async Task<Project?> GetBySlugWithCategoryAsync(string slug, CancellationToken ct = default)
        => await _dbSet.AsNoTracking()
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Slug == slug, ct);
}

public class BlogRepository : GenericRepository<BlogPost>, IBlogRepository
{
    public BlogRepository(AppDbContext context) : base(context) { }

    public async Task<(IReadOnlyList<BlogPost> Items, int TotalCount)> GetPagedAsync(
        string? categorySlug,
        string? searchTerm,
        int pageNumber,
        int pageSize,
        bool includeUnpublished,
        CancellationToken ct = default)
    {
        var query = _dbSet.AsNoTracking().Include(b => b.Category).AsQueryable();

        if (!includeUnpublished)
        {
            query = query.Where(b => b.IsPublished);
        }

        if (!string.IsNullOrWhiteSpace(categorySlug))
        {
            var slug = categorySlug.Trim().ToLower();
            query = query.Where(b => b.Category != null && b.Category.Slug.ToLower() == slug);
        }

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim().ToLower();
            query = query.Where(b =>
                b.Title.ToLower().Contains(term) ||
                b.Excerpt.ToLower().Contains(term) ||
                b.AuthorName.ToLower().Contains(term) ||
                b.TagsJson.ToLower().Contains(term));
        }

        var totalCount = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(b => b.PublishedAt ?? b.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return (items, totalCount);
    }

    public async Task<IReadOnlyList<BlogPost>> GetRecentPublishedAsync(int count, CancellationToken ct = default)
        => await _dbSet.AsNoTracking()
            .Include(b => b.Category)
            .Where(b => b.IsPublished)
            .OrderByDescending(b => b.PublishedAt ?? b.CreatedAt)
            .Take(count)
            .ToListAsync(ct);

    public async Task<BlogPost?> GetBySlugWithCategoryAsync(string slug, CancellationToken ct = default)
        => await _dbSet
            .Include(b => b.Category)
            .FirstOrDefaultAsync(b => b.Slug == slug, ct);

    public async Task<IReadOnlyList<BlogPost>> GetRelatedPublishedAsync(Guid categoryId, Guid excludePostId, int count, CancellationToken ct = default)
        => await _dbSet.AsNoTracking()
            .Include(b => b.Category)
            .Where(b => b.IsPublished && b.CategoryId == categoryId && b.Id != excludePostId)
            .OrderByDescending(b => b.PublishedAt ?? b.CreatedAt)
            .Take(count)
            .ToListAsync(ct);
}
