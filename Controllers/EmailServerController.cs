using Microsoft.AspNetCore.Mvc;
using SuperEmailServers.Mvc.Models;
using SuperEmailServers.Mvc.Services;

namespace SuperEmailServers.Mvc.Controllers;

public class EmailServerController : Controller
{
    private readonly IEmailCatalogService _catalog;

    public EmailServerController(IEmailCatalogService catalog)
    {
        _catalog = catalog;
    }

    [HttpGet]
    public IActionResult Index()
    {
        var model = BuildPageViewModel(
            _catalog,
            TempData["EnquirySuccess"] as bool?,
            TempData["EnquiryRef"]?.ToString(),
            TempData["EnquiryMessage"]?.ToString(),
            "/EmailServer");
        return View(model);
    }

    internal static EmailServicePageViewModel BuildPageViewModel(
        IEmailCatalogService catalog,
        bool? enquirySubmitted = null,
        string? enquiryRef = null,
        string? enquiryMessage = null,
        string returnUrl = "/")
    {
        var offering = catalog.GetEmailServerOffering();
        return new EmailServicePageViewModel
        {
            Service = offering,
            AllServices = catalog.GetSixServiceOfferings(),
            EnquiryForm = EmailServiceEnquiryController.BuildEmbeddedViewModel(
                catalog, offering.Slug, enquirySubmitted, enquiryRef, enquiryMessage, returnUrl),
            FaqSection = new FaqSectionViewModel
            {
                Eyebrow = "GOT QUESTIONS?",
                Heading = "Frequently Asked Questions",
                Subtitle = "Clear answers on business email hosting, domain setup, features, pricing and security.",
                SearchPlaceholder = "Search email FAQs (e.g., domain, spam, storage, upgrade)...",
                Categories = catalog.GetEmailServerFaqCategories(),
                Items = offering.Faqs,
                AccordionId = "emailServerFaqAccordion"
            }
        };
    }
}
