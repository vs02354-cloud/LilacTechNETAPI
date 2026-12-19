namespace LilacTechSys.API.DTOs;

public class HomepageStatDto
{
    public string Value { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
}

public class HomepageOverviewDto
{
    public List<ServiceDto> Services { get; set; } = new();
    public List<ProjectDto> FeaturedProjects { get; set; } = new();
    public List<BlogPostDto> RecentBlogs { get; set; } = new();
    public List<TestimonialDto> Testimonials { get; set; } = new();
    public List<TeamMemberDto> TeamMembers { get; set; } = new();
    public List<HomepageStatDto> Stats { get; set; } = new();
}
