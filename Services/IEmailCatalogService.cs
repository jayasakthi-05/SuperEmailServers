using SuperEmailServers.Mvc.Models;

namespace SuperEmailServers.Mvc.Services;

/// <summary>
/// Provides trusted server-side email service definitions, packages, FAQs, and provider options.
/// </summary>
public interface IEmailCatalogService
{
    EmailServiceOffering GetEmailServerOffering();
    IReadOnlyList<EmailServiceOffering> GetSixServiceOfferings();
    IReadOnlyList<EmailServiceOffering> GetAllOfferings();
    EmailServiceOffering? GetOfferingBySlug(string? serviceSlug);
    EmailPackagePlan? GetPackageBySlug(string? serviceSlug, string? packageSlug);
    IReadOnlyList<string> GetExistingProviderOptions();
    IReadOnlyList<string> GetEmailServerFaqCategories();
}
