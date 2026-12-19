using LilacTechSys.API.Entities;
using Microsoft.EntityFrameworkCore;

namespace LilacTechSys.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<AdminUser> AdminUsers => Set<AdminUser>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Service> Services => Set<Service>();
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<BlogPost> BlogPosts => Set<BlogPost>();
    public DbSet<JobOpening> JobOpenings => Set<JobOpening>();
    public DbSet<JobApplication> JobApplications => Set<JobApplication>();
    public DbSet<ContactMessage> ContactMessages => Set<ContactMessage>();
    public DbSet<QuoteRequest> QuoteRequests => Set<QuoteRequest>();
    public DbSet<Subscriber> Subscribers => Set<Subscriber>();
    public DbSet<TeamMember> TeamMembers => Set<TeamMember>();
    public DbSet<Testimonial> Testimonials => Set<Testimonial>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<AdminUser>(entity =>
        {
            entity.ToTable("AdminUsers", "public");
            entity.HasIndex(e => e.Email).IsUnique();
            entity.HasIndex(e => e.Username).IsUnique();
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.ToTable("Categories", "public");
            entity.HasIndex(e => e.Slug).IsUnique();
        });

        modelBuilder.Entity<Service>(entity =>
        {
            entity.ToTable("Services", "public");
            entity.HasIndex(e => e.Slug).IsUnique();
        });

        modelBuilder.Entity<Project>(entity =>
        {
            entity.ToTable("Projects", "public");
            entity.HasIndex(e => e.Slug).IsUnique();
            entity.HasIndex(e => e.CategoryId);
            entity.HasOne(e => e.Category)
                  .WithMany(c => c.Projects)
                  .HasForeignKey(e => e.CategoryId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<BlogPost>(entity =>
        {
            entity.ToTable("BlogPosts", "public");
            entity.HasIndex(e => e.Slug).IsUnique();
            entity.HasIndex(e => e.CategoryId);
            entity.HasOne(e => e.Category)
                  .WithMany(c => c.BlogPosts)
                  .HasForeignKey(e => e.CategoryId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<JobOpening>(entity =>
        {
            entity.ToTable("JobOpenings", "public");
            entity.HasIndex(e => e.Slug).IsUnique();
        });

        modelBuilder.Entity<JobApplication>(entity =>
        {
            entity.ToTable("JobApplications", "public");
            entity.HasIndex(e => e.JobOpeningId);
            entity.HasOne(e => e.JobOpening)
                  .WithMany(j => j.Applications)
                  .HasForeignKey(e => e.JobOpeningId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ContactMessage>(entity =>
        {
            entity.ToTable("ContactMessages", "public");
        });

        modelBuilder.Entity<QuoteRequest>(entity =>
        {
            entity.ToTable("QuoteRequests", "public");
            entity.Property(e => e.EstimatedQuoteAmount).HasColumnType("numeric");
        });

        modelBuilder.Entity<Subscriber>(entity =>
        {
            entity.ToTable("Subscribers", "public");
            entity.HasIndex(e => e.Email).IsUnique();
        });

        modelBuilder.Entity<TeamMember>(entity =>
        {
            entity.ToTable("TeamMembers", "public");
        });

        modelBuilder.Entity<Testimonial>(entity =>
        {
            entity.ToTable("Testimonials", "public");
        });
    }
}
