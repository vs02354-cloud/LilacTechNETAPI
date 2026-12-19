using LilacTechSys.API.DTOs;
using LilacTechSys.API.Entities;
using LilacTechSys.API.Services;
using Microsoft.EntityFrameworkCore;

namespace LilacTechSys.API.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        var now = DateTime.UtcNow;

        if (!await db.AdminUsers.AnyAsync())
        {
            db.AdminUsers.Add(new AdminUser
            {
                Id = Guid.NewGuid(),
                Username = "admin",
                Email = "admin@lilactechsys.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                FullName = "System Administrator",
                Role = 1,
                IsActive = true,
                CreatedAt = now
            });
            await db.SaveChangesAsync();
        }

        if (!await db.Categories.AnyAsync())
        {
            var categories = new List<Category>
            {
                new() { Id = Guid.NewGuid(), Name = "Cloud & DevOps", Slug = "cloud-devops", Description = "Kubernetes, multi-cloud infrastructure, and automated CI/CD platforms.", DisplayOrder = 1, CreatedAt = now },
                new() { Id = Guid.NewGuid(), Name = "Fintech Systems", Slug = "fintech", Description = "High-throughput payment rails, ledgers, and compliance engines.", DisplayOrder = 2, CreatedAt = now },
                new() { Id = Guid.NewGuid(), Name = "Healthcare IT", Slug = "healthcare", Description = "HIPAA-compliant patient portals and interoperability systems.", DisplayOrder = 3, CreatedAt = now },
                new() { Id = Guid.NewGuid(), Name = "AI & Data Engineering", Slug = "ai-data", Description = "Real-time telemetry pipelines, analytics, and applied ML.", DisplayOrder = 4, CreatedAt = now },
                new() { Id = Guid.NewGuid(), Name = "Cybersecurity", Slug = "cybersecurity", Description = "Zero-trust architectures, IAM, and continuous security compliance.", DisplayOrder = 5, CreatedAt = now }
            };
            db.Categories.AddRange(categories);
            await db.SaveChangesAsync();
        }

        if (!await db.Services.AnyAsync())
        {
            var services = new List<Service>
            {
                new()
                {
                    Id = Guid.NewGuid(),
                    Title = "Web Development",
                    Slug = "web-development",
                    ShortDescription = "High-performance enterprise web portals, SaaS platforms, and progressive web applications.",
                    DetailedDescription = "We engineer resilient, SEO-ready web applications using React, Next.js, and .NET Core APIs designed for sub-second response times and effortless horizontal scale.",
                    Icon = "Globe",
                    FeaturesJson = JsonHelper.Serialize(new[] { "Multi-Tenant SaaS Architecture", "SSR & Edge Caching", "Real-Time WebSocket Streams", "WCAG 2.1 AA Accessibility" }),
                    BenefitsJson = JsonHelper.Serialize(new[] { "40% faster page load performance", "99.99% production uptime SLA", "Zero vendor lock-in codebase" }),
                    TechnologiesJson = JsonHelper.Serialize(new[] { "React", "TypeScript", "Next.js", ".NET 9", "PostgreSQL" }),
                    DisplayOrder = 1,
                    IsActive = true,
                    CreatedAt = now
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    Title = "Mobile App Development",
                    Slug = "mobile-app-development",
                    ShortDescription = "Native-grade iOS and Android applications built for offline resilience and fluid UX.",
                    DetailedDescription = "From fintech wallets to field-operations mobile apps, we deliver cross-platform and native mobile experiences backed by encrypted local storage and biometric auth.",
                    Icon = "Smartphone",
                    FeaturesJson = JsonHelper.Serialize(new[] { "iOS & Android Parity", "Biometric & OAuth2 Auth", "Offline-First Sync", "Push & Telemetry Pipelines" }),
                    BenefitsJson = JsonHelper.Serialize(new[] { "Shared codebase cuts TTM by 45%", "60fps animations on mid-tier devices", "Automated App Store & Play CI/CD" }),
                    TechnologiesJson = JsonHelper.Serialize(new[] { "React Native", "Flutter", "Swift", "Kotlin", "GraphQL" }),
                    DisplayOrder = 2,
                    IsActive = true,
                    CreatedAt = now
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    Title = "Custom Software Engineering",
                    Slug = "custom-software",
                    ShortDescription = "Bespoke ERP integrations, distributed APIs, and mission-critical business automation.",
                    DetailedDescription = "We replace brittle legacy monoliths with clean domain-driven .NET microservices, repository-backed data layers, and event-driven message buses.",
                    Icon = "Code2",
                    FeaturesJson = JsonHelper.Serialize(new[] { "Domain-Driven Design", "Legacy Monolith Modernization", "Event-Driven Microservices", "Automated Integration Testing" }),
                    BenefitsJson = JsonHelper.Serialize(new[] { "Eliminates manual operational bottlenecks", "Full 100% IP & source ownership", "Predictable long-term maintainability" }),
                    TechnologiesJson = JsonHelper.Serialize(new[] { "C# / .NET 9", "PostgreSQL", "Kafka", "RabbitMQ", "gRPC" }),
                    DisplayOrder = 3,
                    IsActive = true,
                    CreatedAt = now
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    Title = "Cloud & DevOps",
                    Slug = "cloud-and-devops",
                    ShortDescription = "Multi-region Kubernetes orchestration, Terraform IaC, and zero-downtime CI/CD pipelines.",
                    DetailedDescription = "Our cloud architects automate provisioning, observability, and failover across AWS and Azure so engineering teams ship daily with complete confidence.",
                    Icon = "Cloud",
                    FeaturesJson = JsonHelper.Serialize(new[] { "Kubernetes & Helm Orchestration", "Terraform Infrastructure as Code", "Blue-Green Zero-Downtime Deploys", "Prometheus & Grafana Observability" }),
                    BenefitsJson = JsonHelper.Serialize(new[] { "Up to 35% cloud spend optimization", "Recovery Time Objective under 5 mins", "SOC 2 audit-ready pipelines" }),
                    TechnologiesJson = JsonHelper.Serialize(new[] { "AWS", "Azure", "Docker", "Kubernetes", "Terraform" }),
                    DisplayOrder = 4,
                    IsActive = true,
                    CreatedAt = now
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    Title = "UI/UX Design & Strategy",
                    Slug = "ui-ux-design",
                    ShortDescription = "Human-centered design systems, interactive prototypes, and enterprise UX audits.",
                    DetailedDescription = "We craft cohesive multi-brand Figma token systems and intuitive enterprise workflows that reduce user onboarding friction and boost conversion.",
                    Icon = "Palette",
                    FeaturesJson = JsonHelper.Serialize(new[] { "Design Token Systems", "Interactive Figma Prototypes", "Usability & Funnel Audits", "Dark/Light Adaptive Themes" }),
                    BenefitsJson = JsonHelper.Serialize(new[] { "2x faster frontend feature velocity", "Higher user adoption & retention", "Consistent cross-product branding" }),
                    TechnologiesJson = JsonHelper.Serialize(new[] { "Figma", "Tailwind CSS", "Storybook", "Framer Motion" }),
                    DisplayOrder = 5,
                    IsActive = true,
                    CreatedAt = now
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    Title = "Cybersecurity & Compliance",
                    Slug = "cybersecurity",
                    ShortDescription = "Zero-trust perimeter architecture, penetration testing, and SOC 2 / ISO 27001 readiness.",
                    DetailedDescription = "Security embedded from commit to cloud. We implement strict JWT/RBAC controls, automated SAST/DAST scanning, and encrypted secret governance.",
                    Icon = "ShieldCheck",
                    FeaturesJson = JsonHelper.Serialize(new[] { "Zero-Trust IAM & RBAC", "OWASP Top-10 Hardening", "Automated Vulnerability Scanning", "Compliance Evidence Automation" }),
                    BenefitsJson = JsonHelper.Serialize(new[] { "Pass enterprise security reviews faster", "Real-time anomaly alerting", "End-to-end encryption at rest & transit" }),
                    TechnologiesJson = JsonHelper.Serialize(new[] { "OAuth 2.0", "OpenID Connect", "HashiCorp Vault", "Cloudflare WAF" }),
                    DisplayOrder = 6,
                    IsActive = true,
                    CreatedAt = now
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    Title = "IT Consulting & Advisory",
                    Slug = "it-consulting",
                    ShortDescription = "Fractional CTO advisory, architecture due diligence, and multi-year digital roadmaps.",
                    DetailedDescription = "Partner with principal architects to evaluate build-vs-buy decisions, resolve scaling bottlenecks, and align engineering investment with revenue KPIs.",
                    Icon = "Briefcase",
                    FeaturesJson = JsonHelper.Serialize(new[] { "Architecture Health Audits", "Cloud Migration Roadmaps", "Engineering Team Topology", "M&A Technical Due Diligence" }),
                    BenefitsJson = JsonHelper.Serialize(new[] { "De-risks high-stakes replatforming", "Clear quarterly delivery milestones", "Objective vendor & stack selection" }),
                    TechnologiesJson = JsonHelper.Serialize(new[] { "TOGAF", "C4 Modeling", "DORA Metrics", "FinOps" }),
                    DisplayOrder = 7,
                    IsActive = true,
                    CreatedAt = now
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    Title = "Maintenance & 24/7 Support",
                    Slug = "maintenance-and-support",
                    ShortDescription = "SLA-backed site reliability engineering, continuous patching, and 15-minute incident response.",
                    DetailedDescription = "Keep mission-critical systems healthy around the clock with proactive dependency patching, database tuning, and dedicated on-call SRE coverage.",
                    Icon = "Headphones",
                    FeaturesJson = JsonHelper.Serialize(new[] { "24/7 On-Call SRE Desk", "Proactive Database Tuning", "Automated Dependency Patching", "Monthly SLA Health Reports" }),
                    BenefitsJson = JsonHelper.Serialize(new[] { "15-minute critical incident SLA", "Prevents costly unplanned downtime", "Continuous performance regression checks" }),
                    TechnologiesJson = JsonHelper.Serialize(new[] { "PagerDuty", "Datadog", "OpenTelemetry", "PostgreSQL" }),
                    DisplayOrder = 8,
                    IsActive = true,
                    CreatedAt = now
                }
            };
            db.Services.AddRange(services);
            await db.SaveChangesAsync();
        }

        var allCategories = await db.Categories.OrderBy(c => c.DisplayOrder).ToListAsync();
        if (!await db.Projects.AnyAsync() && allCategories.Count > 0)
        {
            var fintechCat = allCategories.FirstOrDefault(c => c.Slug == "fintech") ?? allCategories[0];
            var cloudCat = allCategories.FirstOrDefault(c => c.Slug == "cloud-devops") ?? allCategories[0];
            var healthCat = allCategories.FirstOrDefault(c => c.Slug == "healthcare") ?? allCategories[0];
            var aiCat = allCategories.FirstOrDefault(c => c.Slug == "ai-data") ?? allCategories[0];

            var projects = new List<Project>
            {
                new()
                {
                    Id = Guid.NewGuid(),
                    Title = "Real-Time Global Treasury & Clearing Mesh",
                    Slug = "aura-global-treasury-mesh",
                    ClientName = "Aura Financial",
                    Summary = "Re-architected a legacy batch settlement platform into an event-driven .NET 9 and PostgreSQL clearing engine handling 85,000+ TPS.",
                    FullDescription = "Aura Financial needed sub-200ms cross-border settlement visibility across 28 currencies with full cryptographic auditability.",
                    Challenge = "End-of-day batch jobs created 6-hour reconciliation delays and frequent lock contention during peak FX market opens.",
                    Solution = "Implemented CQRS with partitioned PostgreSQL 16 read replicas, Redis distributed locks, and idempotent settlement workers.",
                    ResultsJson = JsonHelper.Serialize(new[]
                    {
                        new ProjectResultMetricDto { Metric = "< 140 ms", Label = "P99 Settlement Latency" },
                        new ProjectResultMetricDto { Metric = "99.995%", Label = "Annualized Uptime" },
                        new ProjectResultMetricDto { Metric = "42%", Label = "Cloud Cost Reduction" }
                    }),
                    ThumbnailUrl = "https://images.unsplash.com/photo-1551288049-bebda4e38f71?auto=format&fit=crop&w=1000&q=80",
                    BannerUrl = "https://images.unsplash.com/photo-1551288049-bebda4e38f71?auto=format&fit=crop&w=1400&q=80",
                    GalleryJson = JsonHelper.Serialize(Array.Empty<string>()),
                    TechStackJson = JsonHelper.Serialize(new[] { ".NET 9", "PostgreSQL 16", "Redis", "Kafka", "React" }),
                    ProjectUrl = "https://lilactechsys.com",
                    CategoryId = fintechCat.Id,
                    IsFeatured = true,
                    DisplayOrder = 1,
                    CreatedAt = now
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    Title = "Multi-Region HIPAA Clinical Interoperability Hub",
                    Slug = "apexhealth-clinical-interoperability-hub",
                    ClientName = "ApexHealth Network",
                    Summary = "Unified 40+ hospital EHR feeds into a zero-trust FHIR R4 API gateway serving 2.4M active patients.",
                    FullDescription = "Built a unified clinical data exchange layer with field-level encryption, consent tracking, and real-time clinician dashboards.",
                    Challenge = "Fragmented HL7 v2 feeds caused delayed referrals and inconsistent patient medication histories across regional clinics.",
                    Solution = "Engineered an asynchronous HL7-to-FHIR normalization pipeline deployed across multi-AZ Kubernetes clusters with automated audit logging.",
                    ResultsJson = JsonHelper.Serialize(new[]
                    {
                        new ProjectResultMetricDto { Metric = "2.4M+", Label = "Active Patient Profiles" },
                        new ProjectResultMetricDto { Metric = "100%", Label = "HIPAA & SOC 2 Compliance" },
                        new ProjectResultMetricDto { Metric = "3.2x", Label = "Faster Triage Onboarding" }
                    }),
                    ThumbnailUrl = "https://images.unsplash.com/photo-1576091160399-112ba8d25d1d?auto=format&fit=crop&w=1000&q=80",
                    BannerUrl = "https://images.unsplash.com/photo-1576091160399-112ba8d25d1d?auto=format&fit=crop&w=1400&q=80",
                    GalleryJson = JsonHelper.Serialize(Array.Empty<string>()),
                    TechStackJson = JsonHelper.Serialize(new[] { "ASP.NET Core", "FHIR R4", "Kubernetes", "Azure", "PostgreSQL" }),
                    ProjectUrl = "https://lilactechsys.com",
                    CategoryId = healthCat.Id,
                    IsFeatured = true,
                    DisplayOrder = 2,
                    CreatedAt = now
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    Title = "Autonomous Fleet IoT Telemetry & Route Engine",
                    Slug = "omnisupply-iot-telemetry-engine",
                    ClientName = "OmniSupply Logistics",
                    Summary = "Ingests 1.2M GPS & cold-chain sensor events per minute with predictive anomaly alerts and live fleet maps.",
                    FullDescription = "End-to-end IoT telemetry ingestion, cold-chain compliance monitoring, and dispatch optimization suite.",
                    Challenge = "Unindexed time-series tables degraded dashboard queries to 25+ seconds during peak holiday shipping surges.",
                    Solution = "Designed a TimescaleDB hypertable pipeline paired with edge MQTT brokers and SignalR live dispatch consoles.",
                    ResultsJson = JsonHelper.Serialize(new[]
                    {
                        new ProjectResultMetricDto { Metric = "1.2M/min", Label = "Telemetry Events Processed" },
                        new ProjectResultMetricDto { Metric = "18%", Label = "Fuel & Route Savings" },
                        new ProjectResultMetricDto { Metric = "< 300 ms", Label = "Live Fleet Query Time" }
                    }),
                    ThumbnailUrl = "https://images.unsplash.com/photo-1586528116311-ad8dd3c8310d?auto=format&fit=crop&w=1000&q=80",
                    BannerUrl = "https://images.unsplash.com/photo-1586528116311-ad8dd3c8310d?auto=format&fit=crop&w=1400&q=80",
                    GalleryJson = JsonHelper.Serialize(Array.Empty<string>()),
                    TechStackJson = JsonHelper.Serialize(new[] { ".NET 9", "TimescaleDB", "Kafka", "AWS EKS", "React" }),
                    ProjectUrl = "https://lilactechsys.com",
                    CategoryId = aiCat.Id,
                    IsFeatured = true,
                    DisplayOrder = 3,
                    CreatedAt = now
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    Title = "Zero-Downtime Multi-Cloud Kubernetes Migration",
                    Slug = "veloce-multi-cloud-kubernetes",
                    ClientName = "Veloce Retail Group",
                    Summary = "Migrated 65 commerce microservices to GitOps-managed Kubernetes with automated canary rollouts.",
                    FullDescription = "Modernized retail checkout infrastructure ahead of peak global sales events with zero customer-facing downtime.",
                    Challenge = "Manual VM deployments required 4-hour maintenance windows and triggered frequent inventory sync drift.",
                    Solution = "Built Terraform IaC modules, ArgoCD GitOps pipelines, and automated synthetic load gates.",
                    ResultsJson = JsonHelper.Serialize(new[]
                    {
                        new ProjectResultMetricDto { Metric = "0 min", Label = "Migration Downtime" },
                        new ProjectResultMetricDto { Metric = "12x", Label = "Deployment Frequency" },
                        new ProjectResultMetricDto { Metric = "99.99%", Label = "Peak Checkout Availability" }
                    }),
                    ThumbnailUrl = "https://images.unsplash.com/photo-1451187580459-43490279c0fa?auto=format&fit=crop&w=1000&q=80",
                    BannerUrl = "https://images.unsplash.com/photo-1451187580459-43490279c0fa?auto=format&fit=crop&w=1400&q=80",
                    GalleryJson = JsonHelper.Serialize(Array.Empty<string>()),
                    TechStackJson = JsonHelper.Serialize(new[] { "Kubernetes", "Terraform", "Docker", "GitHub Actions", "PostgreSQL" }),
                    ProjectUrl = "https://lilactechsys.com",
                    CategoryId = cloudCat.Id,
                    IsFeatured = true,
                    DisplayOrder = 4,
                    CreatedAt = now
                }
            };
            db.Projects.AddRange(projects);
            await db.SaveChangesAsync();
        }

        if (!await db.BlogPosts.AnyAsync() && allCategories.Count > 0)
        {
            var cloudCat = allCategories.FirstOrDefault(c => c.Slug == "cloud-devops") ?? allCategories[0];
            var secCat = allCategories.FirstOrDefault(c => c.Slug == "cybersecurity") ?? allCategories[0];
            var aiCat = allCategories.FirstOrDefault(c => c.Slug == "ai-data") ?? allCategories[0];

            var posts = new List<BlogPost>
            {
                new()
                {
                    Id = Guid.NewGuid(),
                    Title = "Designing Resilient .NET 9 APIs with the Repository & Unit of Work Pattern",
                    Slug = "resilient-dotnet9-repository-unit-of-work",
                    Excerpt = "How clean repository abstractions, PostgreSQL connection pooling, and transactional boundaries keep enterprise APIs testable and fast.",
                    ContentHtml = "<p>Enterprise backends thrive on clear separation of concerns. By decoupling domain controllers from EF Core persistence via typed repositories and a coordinated Unit of Work, teams gain deterministic testing and effortless query optimization.</p><h3>Key Architectural Pillars</h3><ul><li>Explicit read-only queries with <code>AsNoTracking()</code></li><li>Parameterized filtering and pagination at the database boundary</li><li>Consistent API response envelopes and global exception middleware</li></ul>",
                    CoverImageUrl = "https://images.unsplash.com/photo-1555066931-4365d14bab8c?auto=format&fit=crop&w=1000&q=80",
                    AuthorName = "Arjun Mehta",
                    AuthorRole = "Principal Solutions Architect",
                    CategoryId = cloudCat.Id,
                    TagsJson = JsonHelper.Serialize(new[] { ".NET 9", "Repository Pattern", "PostgreSQL" }),
                    ReadTimeMinutes = 6,
                    ViewCount = 342,
                    IsPublished = true,
                    PublishedAt = now.AddDays(-5),
                    CreatedAt = now.AddDays(-5)
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    Title = "Zero-Trust API Gateways: Practical JWT Rotation & Claim Hygiene",
                    Slug = "zero-trust-api-gateways-jwt-rotation",
                    Excerpt = "Implementing short-lived access tokens, refresh token rotation, and least-privilege role claims in modern web platforms.",
                    ContentHtml = "<p>Static long-lived tokens are one of the highest-impact vulnerabilities in modern SaaS. Short-lived JWT access tokens paired with server-persisted refresh token rotation stop lateral movement cold.</p><h3>Defense-in-Depth Checklist</h3><ul><li>Enforce strict issuer, audience, and clock-skew validation</li><li>Hash user credentials with adaptive BCrypt work factors</li><li>Audit refresh token expiry on every rotation</li></ul>",
                    CoverImageUrl = "https://images.unsplash.com/photo-1563986768609-322da13575f3?auto=format&fit=crop&w=1000&q=80",
                    AuthorName = "Elena Vance",
                    AuthorRole = "VP of Security Engineering",
                    CategoryId = secCat.Id,
                    TagsJson = JsonHelper.Serialize(new[] { "Zero Trust", "JWT", "Cybersecurity" }),
                    ReadTimeMinutes = 5,
                    ViewCount = 289,
                    IsPublished = true,
                    PublishedAt = now.AddDays(-3),
                    CreatedAt = now.AddDays(-3)
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    Title = "PostgreSQL 16 Tuning for High-Concurrency SaaS Workloads",
                    Slug = "postgresql-16-high-concurrency-tuning",
                    Excerpt = "Indexing strategies, JSONB vs normalized columns, and connection multiplexing lessons from scaling beyond 100k concurrent users.",
                    ContentHtml = "<p>PostgreSQL 16 brings substantial I/O and parallel query improvements, yet schema discipline remains the biggest multiplier for predictable p99 latency.</p><h3>Production Lessons</h3><ul><li>Use targeted B-tree indexes on slug and foreign key lookups</li><li>Keep write transactions short to minimize vacuum bloat</li><li>Monitor slow queries with pg_stat_statements continuously</li></ul>",
                    CoverImageUrl = "https://images.unsplash.com/photo-1558494949-ef010cbdcc31?auto=format&fit=crop&w=1000&q=80",
                    AuthorName = "Marcus Chen",
                    AuthorRole = "Lead Data Architect",
                    CategoryId = aiCat.Id,
                    TagsJson = JsonHelper.Serialize(new[] { "PostgreSQL", "Performance", "Databases" }),
                    ReadTimeMinutes = 7,
                    ViewCount = 415,
                    IsPublished = true,
                    PublishedAt = now.AddDays(-1),
                    CreatedAt = now.AddDays(-1)
                }
            };
            db.BlogPosts.AddRange(posts);
            await db.SaveChangesAsync();
        }

        if (!await db.JobOpenings.AnyAsync())
        {
            var jobs = new List<JobOpening>
            {
                new()
                {
                    Id = Guid.NewGuid(),
                    Title = "Senior .NET 9 & Cloud Backend Architect",
                    Slug = "senior-dotnet9-cloud-backend-architect",
                    Department = "Engineering",
                    Location = "Bangalore, India (Hybrid)",
                    Type = "Full-time",
                    ExperienceLevel = "Senior Level (5+ yrs)",
                    Description = "Lead the design of high-throughput .NET Core Web APIs, PostgreSQL data platforms, and resilient microservices for global enterprise clients.",
                    RequirementsJson = JsonHelper.Serialize(new[] { "5+ years with C# and ASP.NET Core", "Deep expertise in PostgreSQL and EF Core", "Production experience with Docker & Kubernetes" }),
                    ResponsibilitiesJson = JsonHelper.Serialize(new[] { "Architect clean repository-driven APIs", "Lead technical design reviews and code quality", "Optimize database queries for sub-200ms SLAs" }),
                    BenefitsJson = JsonHelper.Serialize(new[] { "Competitive base + performance bonus", "$2,500 annual learning stipend", "Comprehensive family healthcare" }),
                    IsActive = true,
                    CreatedAt = now
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    Title = "Principal React & Design Systems Engineer",
                    Slug = "principal-react-design-systems-engineer",
                    Department = "Product & Design",
                    Location = "Remote (Global)",
                    Type = "Full-time",
                    ExperienceLevel = "Senior Level",
                    Description = "Own our enterprise React frontend architecture, accessibility standards, and multi-theme Tailwind design systems.",
                    RequirementsJson = JsonHelper.Serialize(new[] { "4+ years with React, Vite, and modern CSS", "Strong eye for motion, typography, and UX", "Experience integrating RESTful APIs & JWT auth" }),
                    ResponsibilitiesJson = JsonHelper.Serialize(new[] { "Build reusable accessible UI primitives", "Partner with backend architects on API contracts", "Mentor frontend engineers across squads" }),
                    BenefitsJson = JsonHelper.Serialize(new[] { "Remote-first home office grant", "Flexible working hours", "Annual global engineering retreat" }),
                    IsActive = true,
                    CreatedAt = now
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    Title = "Site Reliability & Kubernetes Engineer",
                    Slug = "site-reliability-kubernetes-engineer",
                    Department = "Cloud & DevOps",
                    Location = "Silicon Valley / Remote",
                    Type = "Full-time",
                    ExperienceLevel = "Mid-Senior Level",
                    Description = "Automate multi-region cloud infrastructure, observability stacks, and zero-downtime deployment pipelines.",
                    RequirementsJson = JsonHelper.Serialize(new[] { "Hands-on Terraform and Kubernetes (EKS/AKS)", "Observability with Prometheus, Grafana, OpenTelemetry", "Strong Linux networking & security fundamentals" }),
                    ResponsibilitiesJson = JsonHelper.Serialize(new[] { "Maintain 99.99% production reliability", "Automate CI/CD security & compliance gates", "Lead incident postmortems and capacity planning" }),
                    BenefitsJson = JsonHelper.Serialize(new[] { "Comprehensive healthcare", "Learning & certification budget", "On-call compensation bonus" }),
                    IsActive = true,
                    CreatedAt = now
                }
            };
            db.JobOpenings.AddRange(jobs);
            await db.SaveChangesAsync();
        }

        if (!await db.TeamMembers.AnyAsync())
        {
            var team = new List<TeamMember>
            {
                new()
                {
                    Id = Guid.NewGuid(),
                    FullName = "Arjun Mehta",
                    Role = "Founder & Chief Solutions Architect",
                    Bio = "15+ years architecting distributed .NET and cloud-native financial platforms across North America and APAC.",
                    AvatarUrl = "https://images.unsplash.com/photo-1560250097-0b93528c311a?auto=format&fit=crop&w=600&q=80",
                    Department = "Architecture",
                    LinkedInUrl = "https://linkedin.com",
                    GithubUrl = "https://github.com",
                    DisplayOrder = 1,
                    IsActive = true,
                    CreatedAt = now
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    FullName = "Elena Vance",
                    Role = "VP of Zero-Trust & Cloud Security",
                    Bio = "Former enterprise security lead specializing in SOC 2 automation, IAM federation, and hardened cloud perimeters.",
                    AvatarUrl = "https://images.unsplash.com/photo-1573496359142-b8d87734a5a2?auto=format&fit=crop&w=600&q=80",
                    Department = "Cybersecurity",
                    LinkedInUrl = "https://linkedin.com",
                    TwitterUrl = "https://twitter.com",
                    DisplayOrder = 2,
                    IsActive = true,
                    CreatedAt = now
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    FullName = "Marcus Chen",
                    Role = "Head of Data & PostgreSQL Engineering",
                    Bio = "Specializes in high-concurrency PostgreSQL clusters, TimescaleDB telemetry, and real-time event streaming.",
                    AvatarUrl = "https://images.unsplash.com/photo-1519085360753-af0119f7cbe7?auto=format&fit=crop&w=600&q=80",
                    Department = "Data & AI",
                    LinkedInUrl = "https://linkedin.com",
                    GithubUrl = "https://github.com",
                    DisplayOrder = 3,
                    IsActive = true,
                    CreatedAt = now
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    FullName = "Sophia Laurent",
                    Role = "Director of Product Design & UX",
                    Bio = "Crafts human-centered enterprise workflows and scalable multi-brand Figma design systems.",
                    AvatarUrl = "https://images.unsplash.com/photo-1580489944761-15a19d654956?auto=format&fit=crop&w=600&q=80",
                    Department = "Product & Design",
                    LinkedInUrl = "https://linkedin.com",
                    TwitterUrl = "https://twitter.com",
                    DisplayOrder = 4,
                    IsActive = true,
                    CreatedAt = now
                }
            };
            db.TeamMembers.AddRange(team);
            await db.SaveChangesAsync();
        }

        if (!await db.Testimonials.AnyAsync())
        {
            var testimonials = new List<Testimonial>
            {
                new()
                {
                    Id = Guid.NewGuid(),
                    ClientName = "David Thorne",
                    ClientTitle = "CTO",
                    CompanyName = "Aura Financial",
                    AvatarUrl = "https://images.unsplash.com/photo-1472099645785-5658abf4ff4e?auto=format&fit=crop&w=300&q=80",
                    Rating = 5,
                    Content = "LilacTechSys cut our global FX settlement latency below 140ms with zero downtime during cutover. Their .NET and PostgreSQL mastery is unmatched.",
                    ProjectName = "Real-Time Global Treasury & Clearing Mesh",
                    IsFeatured = true,
                    DisplayOrder = 1,
                    CreatedAt = now
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    ClientName = "Dr. Priya Nair",
                    ClientTitle = "VP of Digital Health",
                    CompanyName = "ApexHealth Network",
                    AvatarUrl = "https://images.unsplash.com/photo-1559839734-2b71ea197ec2?auto=format&fit=crop&w=300&q=80",
                    Rating = 5,
                    Content = "Connecting 40 hospital EHR systems seemed daunting until LilacTechSys delivered our FHIR gateway ahead of schedule and passed HIPAA audit on the first pass.",
                    ProjectName = "Multi-Region HIPAA Clinical Interoperability Hub",
                    IsFeatured = true,
                    DisplayOrder = 2,
                    CreatedAt = now
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    ClientName = "Henrik Lindqvist",
                    ClientTitle = "Head of Platform",
                    CompanyName = "OmniSupply Logistics",
                    AvatarUrl = "https://images.unsplash.com/photo-1507003211169-0a1dd7228f2d?auto=format&fit=crop&w=300&q=80",
                    Rating = 5,
                    Content = "Our dispatchers went from 25-second lags to instant live fleet visibility across 18,000 vehicles. True engineering partners.",
                    ProjectName = "Autonomous Fleet IoT Telemetry & Route Engine",
                    IsFeatured = true,
                    DisplayOrder = 3,
                    CreatedAt = now
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    ClientName = "Claire Dubois",
                    ClientTitle = "SVP Engineering",
                    CompanyName = "Veloce Retail Group",
                    AvatarUrl = "https://images.unsplash.com/photo-1544005313-94ddf0286df2?auto=format&fit=crop&w=300&q=80",
                    Rating = 5,
                    Content = "Zero downtime during Black Friday peak traffic and 12x faster release cadence after their Kubernetes GitOps transformation.",
                    ProjectName = "Zero-Downtime Multi-Cloud Kubernetes Migration",
                    IsFeatured = true,
                    DisplayOrder = 4,
                    CreatedAt = now
                }
            };
            db.Testimonials.AddRange(testimonials);
            await db.SaveChangesAsync();
        }
    }
}
