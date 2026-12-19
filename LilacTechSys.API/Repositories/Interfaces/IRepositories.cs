using LilacTechSys.API.Entities;

namespace LilacTechSys.API.Repositories.Interfaces;

public interface IAdminUserRepository : IGenericRepository<AdminUser>
{
    Task<AdminUser?> GetByUsernameOrEmailAsync(string usernameOrEmail, CancellationToken ct = default);
    Task<AdminUser?> GetByRefreshTokenAsync(string refreshToken, CancellationToken ct = default);
}

public interface IServiceRepository : IGenericRepository<Service>
{
    Task<IReadOnlyList<Service>> GetServicesOrderedAsync(bool includeInactive, CancellationToken ct = default);
    Task<Service?> GetBySlugAsync(string slug, CancellationToken ct = default);
}

public interface ICategoryRepository : IGenericRepository<Category>
{
    Task<IReadOnlyList<Category>> GetAllOrderedAsync(CancellationToken ct = default);
    Task<Category?> GetBySlugAsync(string slug, CancellationToken ct = default);
}

public interface IProjectRepository : IGenericRepository<Project>
{
    Task<(IReadOnlyList<Project> Items, int TotalCount)> GetPagedAsync(
        string? categorySlug,
        string? searchTerm,
        int pageNumber,
        int pageSize,
        CancellationToken ct = default);
    Task<IReadOnlyList<Project>> GetFeaturedAsync(CancellationToken ct = default);
    Task<Project?> GetBySlugWithCategoryAsync(string slug, CancellationToken ct = default);
}

public interface IBlogRepository : IGenericRepository<BlogPost>
{
    Task<(IReadOnlyList<BlogPost> Items, int TotalCount)> GetPagedAsync(
        string? categorySlug,
        string? searchTerm,
        int pageNumber,
        int pageSize,
        bool includeUnpublished,
        CancellationToken ct = default);
    Task<IReadOnlyList<BlogPost>> GetRecentPublishedAsync(int count, CancellationToken ct = default);
    Task<BlogPost?> GetBySlugWithCategoryAsync(string slug, CancellationToken ct = default);
    Task<IReadOnlyList<BlogPost>> GetRelatedPublishedAsync(Guid categoryId, Guid excludePostId, int count, CancellationToken ct = default);
}

public interface ICareerRepository : IGenericRepository<JobOpening>
{
    Task<IReadOnlyList<JobOpening>> GetOpeningsAsync(bool includeInactive, CancellationToken ct = default);
    Task<JobOpening?> GetBySlugAsync(string slug, CancellationToken ct = default);
    Task<(IReadOnlyList<JobApplication> Items, int TotalCount)> GetApplicationsPagedAsync(int pageNumber, int pageSize, CancellationToken ct = default);
    Task<IReadOnlyList<JobApplication>> GetAllApplicationsWithJobAsync(CancellationToken ct = default);
    Task<JobApplication?> GetApplicationByIdAsync(Guid applicationId, CancellationToken ct = default);
    Task AddApplicationAsync(JobApplication application, CancellationToken ct = default);
    void UpdateApplication(JobApplication application);
}

public interface IContactRepository : IGenericRepository<ContactMessage>
{
    Task<(IReadOnlyList<ContactMessage> Items, int TotalCount)> GetPagedAsync(int pageNumber, int pageSize, CancellationToken ct = default);
}

public interface IQuoteRepository : IGenericRepository<QuoteRequest>
{
    Task<(IReadOnlyList<QuoteRequest> Items, int TotalCount)> GetPagedAsync(int pageNumber, int pageSize, CancellationToken ct = default);
}

public interface ISubscriberRepository : IGenericRepository<Subscriber>
{
    Task<Subscriber?> GetByEmailAsync(string email, CancellationToken ct = default);
    Task<IReadOnlyList<Subscriber>> GetAllOrderedAsync(CancellationToken ct = default);
}

public interface ITestimonialRepository : IGenericRepository<Testimonial>
{
    Task<IReadOnlyList<Testimonial>> GetOrderedAsync(bool featuredOnly, CancellationToken ct = default);
}

public interface ITeamMemberRepository : IGenericRepository<TeamMember>
{
    Task<IReadOnlyList<TeamMember>> GetOrderedAsync(bool includeInactive, CancellationToken ct = default);
}
