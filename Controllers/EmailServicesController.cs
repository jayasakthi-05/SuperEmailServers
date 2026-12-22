using Microsoft.AspNetCore.Mvc;
using SuperEmailServers.Mvc.Models;
using SuperEmailServers.Mvc.Services;

namespace SuperEmailServers.Mvc.Controllers;

public class EmailServicesController : Controller
{
    private readonly IEmailCatalogService _catalog;

    public EmailServicesController(IEmailCatalogService catalog)
    {
        _catalog = catalog;
    }

    [HttpGet]
    public IActionResult Details(string slug)
    {
        var offering = _catalog.GetOfferingBySlug(slug);
        if (offering is null || string.Equals(offering.Slug, "email-server", StringComparison.OrdinalIgnoreCase))
        {
            return NotFound();
        }

        var categories = new List<string> { "All FAQs" };
        categories.AddRange(offering.Faqs.Select(f => f.Category).Distinct());

        var model = new EmailServicePageViewModel
        {
            Service = offering,
            AllServices = _catalog.GetSixServiceOfferings(),
            EnquiryForm = EmailServiceEnquiryController.BuildEmbeddedViewModel(
                _catalog,
                offering.Slug,
                TempData["EnquirySuccess"] as bool?,
                TempData["EnquiryRef"]?.ToString(),
                TempData["EnquiryMessage"]?.ToString(),
                offering.RouteUrl),
            FaqSection = new FaqSectionViewModel
            {
                Eyebrow = $"{offering.Name} FAQs",
                Heading = $"{offering.Name} Frequently Asked Questions",
                Subtitle = $"Key details about {offering.Name} licensing, mailbox access, security and setup.",
                SearchPlaceholder = $"Search {offering.Name} FAQs...",
                Categories = categories,
                Items = offering.Faqs,
                AccordionId = $"faqAccordion-{offering.Slug}"
            }
        };

        return View(offering.Slug switch
        {
            "hybrid-email" => "HybridEmail",
            "business-email" => "BusinessEmail",
            "titan-business-email" => "TitanBusinessEmail",
            "enterprise-email" => "EnterpriseEmail",
            "google-workspace" => "GoogleWorkspace",
            "microsoft-365" => "Microsoft365",
            "zoho-mail" => "ZohoMail",
            _ => "ServiceDetails"
        }, model);
    }
}
