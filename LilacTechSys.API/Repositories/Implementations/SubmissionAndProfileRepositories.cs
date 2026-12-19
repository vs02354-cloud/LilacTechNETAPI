using LilacTechSys.API.Data;
using LilacTechSys.API.Entities;
using LilacTechSys.API.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LilacTechSys.API.Repositories.Implementations;

public class CareerRepository : GenericRepository<JobOpening>, ICareerRepository
{
    public CareerRepository(AppDbContext context) : base(context) { }

    public async Task<IReadOnlyList<JobOpening>> GetOpeningsAsync(bool includeInactive, CancellationToken ct = default)
    {
        var query = _dbSet.AsNoTracking();
        if (!includeInactive)
        {
            query = query.Where(j => j.IsActive);
        }
        return await query.OrderByDescending(j => j.CreatedAt).ToListAsync(ct);
    }

    public async Task<JobOpening?> GetBySlugAsync(string slug, CancellationToken ct = default)
        => await _dbSet.AsNoTracking().FirstOrDefaultAsync(j => j.Slug == slug, ct);

    public async Task<(IReadOnlyList<JobApplication> Items, int TotalCount)> GetApplicationsPagedAsync(
        int pageNumber, int pageSize, CancellationToken ct = default)
    {
        var query = _context.JobApplications
            .AsNoTracking()
            .Include(a => a.JobOpening)
            .OrderByDescending(a => a.CreatedAt);

        var totalCount = await query.CountAsync(ct);
        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return (items, totalCount);
    }

    public async Task<IReadOnlyList<JobApplication>> GetAllApplicationsWithJobAsync(CancellationToken ct = default)
        => await _context.JobApplications
            .AsNoTracking()
            .Include(a => a.JobOpening)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync(ct);

    public async Task<JobApplication?> GetApplicationByIdAsync(Guid applicationId, CancellationToken ct = default)
        => await _context.JobApplications
            .Include(a => a.JobOpening)
            .FirstOrDefaultAsync(a => a.Id == applicationId, ct);

    public async Task AddApplicationAsync(JobApplication application, CancellationToken ct = default)
        => await _context.JobApplications.AddAsync(application, ct);

    public void UpdateApplication(JobApplication application)
        => _context.JobApplications.Update(application);
}

public class ContactRepository : GenericRepository<ContactMessage>, IContactRepository
{
    public ContactRepository(AppDbContext context) : base(context) { }

    public async Task<(IReadOnlyList<ContactMessage> Items, int TotalCount)> GetPagedAsync(
        int pageNumber, int pageSize, CancellationToken ct = default)
    {
        var query = _dbSet.AsNoTracking().OrderByDescending(c => c.CreatedAt);
        var totalCount = await query.CountAsync(ct);
        var items = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        return (items, totalCount);
    }
}

public class QuoteRepository : GenericRepository<QuoteRequest>, IQuoteRepository
{
    public QuoteRepository(AppDbContext context) : base(context) { }

    public async Task<(IReadOnlyList<QuoteRequest> Items, int TotalCount)> GetPagedAsync(
        int pageNumber, int pageSize, CancellationToken ct = default)
    {
        var query = _dbSet.AsNoTracking().OrderByDescending(q => q.CreatedAt);
        var totalCount = await query.CountAsync(ct);
        var items = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        return (items, totalCount);
    }
}

public class SubscriberRepository : GenericRepository<Subscriber>, ISubscriberRepository
{
    public SubscriberRepository(AppDbContext context) : base(context) { }

    public async Task<Subscriber?> GetByEmailAsync(string email, CancellationToken ct = default)
    {
        var normalized = email.Trim().ToLower();
        return await _dbSet.FirstOrDefaultAsync(s => s.Email.ToLower() == normalized, ct);
    }

    public async Task<IReadOnlyList<Subscriber>> GetAllOrderedAsync(CancellationToken ct = default)
        => await _dbSet.AsNoTracking().OrderByDescending(s => s.SubscribedAt).ToListAsync(ct);
}

public class TestimonialRepository : GenericRepository<Testimonial>, ITestimonialRepository
{
    public TestimonialRepository(AppDbContext context) : base(context) { }

    public async Task<IReadOnlyList<Testimonial>> GetOrderedAsync(bool featuredOnly, CancellationToken ct = default)
    {
        var query = _dbSet.AsNoTracking();
        if (featuredOnly)
        {
            query = query.Where(t => t.IsFeatured);
        }
        return await query.OrderBy(t => t.DisplayOrder).ThenByDescending(t => t.CreatedAt).ToListAsync(ct);
    }
}

public class TeamMemberRepository : GenericRepository<TeamMember>, ITeamMemberRepository
{
    public TeamMemberRepository(AppDbContext context) : base(context) { }

    public async Task<IReadOnlyList<TeamMember>> GetOrderedAsync(bool includeInactive, CancellationToken ct = default)
    {
        var query = _dbSet.AsNoTracking();
        if (!includeInactive)
        {
            query = query.Where(m => m.IsActive);
        }
        return await query.OrderBy(m => m.DisplayOrder).ThenBy(m => m.FullName).ToListAsync(ct);
    }
}
