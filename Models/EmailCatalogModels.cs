namespace SuperEmailServers.Mvc.Models;

/// <summary>
/// Represents an icon + title + description card used across reference service sections.
/// </summary>
public class ServiceContentCard
{
    public required string IconClass { get; init; }
    public required string Title { get; init; }
    public required string Description { get; init; }
}

/// <summary>
/// Represents a trusted email service offering, its rich reference sections, and packages.
/// </summary>
public class EmailServiceOffering
{
    public required string Slug { get; init; }
    public required string Name { get; init; }
    public required string Tagline { get; init; }
    public required string ShortDescription { get; init; }
    public required string OverviewHeading { get; init; }
    public required string OverviewBody { get; init; }
    public required string BestSuitedFor { get; init; }
    public required string RouteUrl { get; init; }
    public required string IconClass { get; init; }
    public string LogoImagePath { get; init; } = "/images/logo-mark.svg";
    public string HeroImagePath { get; init; } = "/images/email-services-hero.png";
    public int AnnualBillingMonths { get; init; } = 10;
    public required string InclusionNote { get; init; }
    public required IReadOnlyList<string> KeyFeatures { get; init; }
    public required IReadOnlyList<ServiceContentCard> Benefits { get; init; }
    public IReadOnlyList<ServiceContentCard> SecurityHighlights { get; init; } = Array.Empty<ServiceContentCard>();
    public required IReadOnlyList<ServiceContentCard> TechSpecs { get; init; }
    public required IReadOnlyList<ServiceContentCard> Audiences { get; init; }
    public required IReadOnlyList<EmailPackagePlan> Packages { get; init; }
    public required IReadOnlyList<FaqEntry> Faqs { get; init; }
}

/// <summary>
/// Represents a verified package tier under an email service offering.
/// </summary>
public class EmailPackagePlan
{
    public required string Slug { get; init; }
    public required string Name { get; init; }
    public required string Tagline { get; init; }
    public required string PriceDisplay { get; init; }
    public string? UsdPriceDisplay { get; init; }
    public required string BillingPeriod { get; init; }
    public required string MailboxQuantity { get; init; }
    public required string StorageCapacity { get; init; }
    public required string SupportedDomains { get; init; }
    public required string SecuritySummary { get; init; }
    public required string BackupSummary { get; init; }
    public required string SupportLevel { get; init; }
    public required string PlanInclusionBadge { get; init; }
    public required string Limitations { get; init; }
    public bool IsHighlighted { get; init; }
    public string? HighlightBadge { get; init; }
    public required IReadOnlyList<string> IncludedFeatures { get; init; }
}

/// <summary>
/// Represents a categorized FAQ entry rendered with the reference pill-tab accordion pattern.
/// </summary>
public class FaqEntry
{
    public required string Id { get; init; }
    public required string Category { get; init; }
    public required string Question { get; init; }
    public required string Answer { get; init; }
}

/// <summary>
/// ViewModel for the shared FAQ partial following the reference category-pill + accordion structure.
/// </summary>
public class FaqSectionViewModel
{
    public string Eyebrow { get; init; } = "Frequently Asked Questions";
    public string Heading { get; init; } = "Answers to Common Business Email Questions";
    public string Subtitle { get; init; } = "Browse by category or search below to learn about setup, features, pricing, security and email migration.";
    public string SearchPlaceholder { get; init; } = "Search email FAQs (e.g., domain, migration, IMAP, security)...";
    public required IReadOnlyList<string> Categories { get; init; }
    public required IReadOnlyList<FaqEntry> Items { get; init; }
    public string AccordionId { get; init; } = "faqAccordion";
}

/// <summary>
/// ViewModel for the dedicated /EmailServer page and individual service pages.
/// </summary>
public class EmailServicePageViewModel
{
    public required EmailServiceOffering Service { get; init; }
    public required FaqSectionViewModel FaqSection { get; init; }
    public IReadOnlyList<EmailServiceOffering>? AllServices { get; init; }
    public EmailServiceEnquiryViewModel? EnquiryForm { get; init; }
}

/// <summary>
/// ViewModel for the homepage with the six corporate email services and tabbed FAQs.
/// </summary>
public class HomeIndexViewModel
{
    public required IReadOnlyList<EmailServiceOffering> Services { get; init; }
    public required FaqSectionViewModel FaqSection { get; init; }
}
