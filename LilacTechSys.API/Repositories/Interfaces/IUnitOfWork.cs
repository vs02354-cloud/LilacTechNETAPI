namespace LilacTechSys.API.Repositories.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IAdminUserRepository AdminUsers { get; }
    IServiceRepository Services { get; }
    ICategoryRepository Categories { get; }
    IProjectRepository Projects { get; }
    IBlogRepository BlogPosts { get; }
    ICareerRepository Careers { get; }
    IContactRepository Contacts { get; }
    IQuoteRepository Quotes { get; }
    ISubscriberRepository Subscribers { get; }
    ITestimonialRepository Testimonials { get; }
    ITeamMemberRepository TeamMembers { get; }

    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
