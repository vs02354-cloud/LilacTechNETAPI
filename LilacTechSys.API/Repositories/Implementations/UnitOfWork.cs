using LilacTechSys.API.Data;
using LilacTechSys.API.Repositories.Interfaces;

namespace LilacTechSys.API.Repositories.Implementations;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
        AdminUsers = new AdminUserRepository(context);
        Services = new ServiceRepository(context);
        Categories = new CategoryRepository(context);
        Projects = new ProjectRepository(context);
        BlogPosts = new BlogRepository(context);
        Careers = new CareerRepository(context);
        Contacts = new ContactRepository(context);
        Quotes = new QuoteRepository(context);
        Subscribers = new SubscriberRepository(context);
        Testimonials = new TestimonialRepository(context);
        TeamMembers = new TeamMemberRepository(context);
    }

    public IAdminUserRepository AdminUsers { get; }
    public IServiceRepository Services { get; }
    public ICategoryRepository Categories { get; }
    public IProjectRepository Projects { get; }
    public IBlogRepository BlogPosts { get; }
    public ICareerRepository Careers { get; }
    public IContactRepository Contacts { get; }
    public IQuoteRepository Quotes { get; }
    public ISubscriberRepository Subscribers { get; }
    public ITestimonialRepository Testimonials { get; }
    public ITeamMemberRepository TeamMembers { get; }

    public Task<int> SaveChangesAsync(CancellationToken ct = default)
        => _context.SaveChangesAsync(ct);

    public void Dispose()
        => _context.Dispose();
}
