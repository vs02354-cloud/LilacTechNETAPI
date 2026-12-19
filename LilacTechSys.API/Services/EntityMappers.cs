using System.Text.Json;
using LilacTechSys.API.DTOs;
using LilacTechSys.API.Entities;

namespace LilacTechSys.API.Services;

public static class JsonHelper
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public static List<string> DeserializeStringList(string? json)
    {
        if (string.IsNullOrWhiteSpace(json)) return new List<string>();
        try
        {
            return JsonSerializer.Deserialize<List<string>>(json, Options) ?? new List<string>();
        }
        catch
        {
            return new List<string>();
        }
    }

    public static List<ProjectResultMetricDto> DeserializeResults(string? json)
    {
        if (string.IsNullOrWhiteSpace(json)) return new List<ProjectResultMetricDto>();
        try
        {
            return JsonSerializer.Deserialize<List<ProjectResultMetricDto>>(json, Options) ?? new List<ProjectResultMetricDto>();
        }
        catch
        {
            return new List<ProjectResultMetricDto>();
        }
    }

    public static string Serialize<T>(T value) => JsonSerializer.Serialize(value, Options);

    public static string NormalizeSlug(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return Guid.NewGuid().ToString("N")[..8];
        var chars = input.Trim().ToLowerInvariant()
            .Select(c => char.IsLetterOrDigit(c) ? c : '-')
            .ToArray();
        var slug = new string(chars);
        while (slug.Contains("--")) slug = slug.Replace("--", "-");
        return slug.Trim('-');
    }
}

public static class EntityMappers
{
    public static ServiceDto ToDto(this Service s) => new()
    {
        Id = s.Id,
        Title = s.Title,
        Slug = s.Slug,
        ShortDescription = s.ShortDescription,
        DetailedDescription = s.DetailedDescription,
        Icon = s.Icon,
        Features = JsonHelper.DeserializeStringList(s.FeaturesJson),
        Benefits = JsonHelper.DeserializeStringList(s.BenefitsJson),
        Technologies = JsonHelper.DeserializeStringList(s.TechnologiesJson),
        DisplayOrder = s.DisplayOrder,
        IsActive = s.IsActive,
        CreatedAt = s.CreatedAt,
        UpdatedAt = s.UpdatedAt
    };

    public static CategoryDto ToDto(this Category c) => new()
    {
        Id = c.Id,
        Name = c.Name,
        Slug = c.Slug,
        Description = c.Description,
        DisplayOrder = c.DisplayOrder
    };

    public static ProjectDto ToDto(this Project p) => new()
    {
        Id = p.Id,
        Title = p.Title,
        Slug = p.Slug,
        ClientName = p.ClientName,
        Summary = p.Summary,
        FullDescription = p.FullDescription,
        Challenge = p.Challenge,
        Solution = p.Solution,
        Results = JsonHelper.DeserializeResults(p.ResultsJson),
        ThumbnailUrl = p.ThumbnailUrl,
        BannerUrl = p.BannerUrl,
        Gallery = JsonHelper.DeserializeStringList(p.GalleryJson),
        TechStack = JsonHelper.DeserializeStringList(p.TechStackJson),
        ProjectUrl = p.ProjectUrl,
        CategoryId = p.CategoryId,
        CategoryName = p.Category?.Name ?? "Enterprise",
        IsFeatured = p.IsFeatured,
        DisplayOrder = p.DisplayOrder,
        CreatedAt = p.CreatedAt
    };

    public static BlogPostDto ToDto(this BlogPost b, List<BlogPostDto>? relatedPosts = null) => new()
    {
        Id = b.Id,
        Title = b.Title,
        Slug = b.Slug,
        Excerpt = b.Excerpt,
        ContentHtml = b.ContentHtml,
        CoverImageUrl = b.CoverImageUrl,
        AuthorName = b.AuthorName,
        AuthorRole = b.AuthorRole,
        AuthorAvatarUrl = b.AuthorAvatarUrl,
        CategoryId = b.CategoryId,
        CategoryName = b.Category?.Name ?? "Technology",
        Category = b.Category?.ToDto(),
        Tags = JsonHelper.DeserializeStringList(b.TagsJson),
        ReadTimeMinutes = b.ReadTimeMinutes,
        ViewCount = b.ViewCount,
        IsPublished = b.IsPublished,
        PublishedAt = b.PublishedAt,
        CreatedAt = b.CreatedAt,
        RelatedPosts = relatedPosts
    };

    public static JobOpeningDto ToDto(this JobOpening j) => new()
    {
        Id = j.Id,
        Title = j.Title,
        Slug = j.Slug,
        Department = j.Department,
        Location = j.Location,
        Type = j.Type,
        ExperienceLevel = j.ExperienceLevel,
        Description = j.Description,
        Requirements = JsonHelper.DeserializeStringList(j.RequirementsJson),
        Responsibilities = JsonHelper.DeserializeStringList(j.ResponsibilitiesJson),
        Benefits = JsonHelper.DeserializeStringList(j.BenefitsJson),
        IsActive = j.IsActive,
        Deadline = j.Deadline,
        CreatedAt = j.CreatedAt
    };

    public static JobApplicationDto ToDto(this JobApplication a) => new()
    {
        Id = a.Id,
        JobOpeningId = a.JobOpeningId,
        JobOpening = a.JobOpening is null ? null : new JobOpeningSummaryDto
        {
            Id = a.JobOpening.Id,
            Title = a.JobOpening.Title,
            Slug = a.JobOpening.Slug,
            Department = a.JobOpening.Department
        },
        ApplicantName = a.ApplicantName,
        Email = a.Email,
        Phone = a.Phone,
        ResumeFileName = a.ResumeFileName,
        ResumeFilePath = a.ResumeFilePath,
        CoverLetter = a.CoverLetter,
        PortfolioUrl = a.PortfolioUrl,
        Status = a.Status,
        AdminNotes = a.AdminNotes,
        CreatedAt = a.CreatedAt
    };

    public static ContactMessageDto ToDto(this ContactMessage c) => new()
    {
        Id = c.Id,
        FullName = c.FullName,
        Email = c.Email,
        Phone = c.Phone,
        Subject = c.Subject,
        Message = c.Message,
        IsRead = c.IsRead,
        RespondedAt = c.RespondedAt,
        ResponseNotes = c.ResponseNotes,
        CreatedAt = c.CreatedAt
    };

    public static QuoteRequestDto ToDto(this QuoteRequest q) => new()
    {
        Id = q.Id,
        FullName = q.FullName,
        Email = q.Email,
        Phone = q.Phone,
        Company = q.Company,
        ServiceRequired = q.ServiceRequired,
        BudgetRange = q.BudgetRange,
        Timeline = q.Timeline,
        ProjectDescription = q.ProjectDescription,
        Status = q.Status,
        AdminNotes = q.AdminNotes,
        EstimatedQuoteAmount = q.EstimatedQuoteAmount,
        CreatedAt = q.CreatedAt
    };

    public static TestimonialDto ToDto(this Testimonial t) => new()
    {
        Id = t.Id,
        ClientName = t.ClientName,
        ClientTitle = t.ClientTitle,
        CompanyName = t.CompanyName,
        AvatarUrl = t.AvatarUrl,
        Rating = t.Rating,
        Content = t.Content,
        ProjectName = t.ProjectName,
        IsFeatured = t.IsFeatured,
        DisplayOrder = t.DisplayOrder
    };

    public static TeamMemberDto ToDto(this TeamMember m) => new()
    {
        Id = m.Id,
        FullName = m.FullName,
        Role = m.Role,
        Bio = m.Bio,
        AvatarUrl = m.AvatarUrl,
        Department = m.Department,
        LinkedInUrl = m.LinkedInUrl,
        TwitterUrl = m.TwitterUrl,
        GithubUrl = m.GithubUrl,
        DisplayOrder = m.DisplayOrder,
        IsActive = m.IsActive
    };
}
