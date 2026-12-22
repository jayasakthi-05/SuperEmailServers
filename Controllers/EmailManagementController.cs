using System.Security.Cryptography;
using Microsoft.AspNetCore.Mvc;
using SuperEmailServers.Mvc.Data;
using SuperEmailServers.Mvc.Models;
using SuperEmailServers.Mvc.Services;

namespace SuperEmailServers.Mvc.Controllers;

public class EmailManagementController : Controller
{
    private static readonly IReadOnlyList<string> ManagementProviderOptions =
    [
        "SuperEmailServers.com",
        "Google Workspace",
        "Microsoft 365",
        "Zoho Mail",
        "Titan Business Email",
        "Business Email",
        "Enterprise Email",
        "Hybrid Email",
        "cPanel / Plesk Webmail",
        "Other Email Provider"
    ];

    private static readonly IReadOnlyList<string> SupportTierOptions =
    [
        "Essential",
        "Business",
        "Complete"
    ];

    private readonly ApplicationDbContext _db;
    private readonly IEmailNotificationService _notifier;
    private readonly ILogger<EmailManagementController> _logger;

    public EmailManagementController(
        ApplicationDbContext db,
        IEmailNotificationService notifier,
        ILogger<EmailManagementController> logger)
    {
        _db = db;
        _notifier = notifier;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult Index(string? tier)
    {
        var vm = new EmailManagementViewModel();
        if (!string.IsNullOrWhiteSpace(tier) && SupportTierOptions.Contains(tier, StringComparer.OrdinalIgnoreCase))
        {
            vm.SupportLevel = SupportTierOptions.First(t => string.Equals(t, tier, StringComparison.OrdinalIgnoreCase));
        }

        PopulateReferenceData(vm);

        if (TempData["ManagementSuccess"] as bool? == true)
        {
            vm.IsSubmittedSuccessfully = true;
            vm.ReferenceCode = TempData["ManagementRef"]?.ToString();
            vm.StatusMessage = TempData["ManagementMessage"]?.ToString();
        }

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(EmailManagementViewModel model, CancellationToken cancellationToken)
    {
        if (!ManagementProviderOptions.Contains(model.CurrentEmailProvider))
        {
            ModelState.AddModelError(nameof(model.CurrentEmailProvider), "Please select a valid email provider.");
        }

        if (!SupportTierOptions.Contains(model.SupportLevel))
        {
            ModelState.AddModelError(nameof(model.SupportLevel), "Please select a valid support level.");
        }

        if (!ModelState.IsValid)
        {
            PopulateReferenceData(model);
            return View(model);
        }

        var referenceCode = GenerateReferenceCode();
        var entity = new EmailServiceEnquiry
        {
            ReferenceCode = referenceCode,
            FullName = model.FullName.Trim(),
            CompanyName = "Not Specified",
            BusinessEmail = model.BusinessEmail.Trim(),
            ContactNumber = model.ContactNumber.Trim(),
            Country = "India",
            SelectedServiceSlug = "email-management",
            SelectedServiceName = "Email Management",
            SelectedPackageSlug = model.SupportLevel.ToLowerInvariant(),
            SelectedPackageName = $"{model.SupportLevel} Support",
            VerifiedPackagePrice = "Scope-Based Support",
            ExistingEmailProvider = model.CurrentEmailProvider.Trim(),
            AdditionalRequirements = model.WorkloadNotes?.Trim(),
            ConsentAccepted = true,
            CreatedAtUtc = DateTime.UtcNow,
            ClientIpAddress = HttpContext.Connection.RemoteIpAddress?.ToString()
        };

        try
        {
            _db.EmailServiceEnquiries.Add(entity);
            await _db.SaveChangesAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to persist Email Management onboarding request for {Email}", model.BusinessEmail);
            ModelState.AddModelError(string.Empty, "We could not save your request right now. Please try again.");
            PopulateReferenceData(model);
            return View(model);
        }

        var emailSent = await _notifier.TrySendEnquiryNotificationAsync(entity, cancellationToken);

        TempData["ManagementSuccess"] = true;
        TempData["ManagementRef"] = referenceCode;
        TempData["ManagementMessage"] = emailSent
            ? $"Thank you! Your {model.SupportLevel} email management onboarding request ({model.CurrentEmailProvider}) has been received and assigned to our email team."
            : $"Thank you! Your {model.SupportLevel} email management onboarding request ({model.CurrentEmailProvider}) has been saved under reference {referenceCode}. Our email specialist team will call you shortly.";

        return RedirectToAction(nameof(Index), null, "management-onboarding-form");
    }

    private static void PopulateReferenceData(EmailManagementViewModel vm)
    {
        vm.ProviderOptions = ManagementProviderOptions;
        vm.SupportLevelOptions = SupportTierOptions;
        vm.FaqSection = BuildFaqSection();
    }

    private static FaqSectionViewModel BuildFaqSection() => new()
    {
        Eyebrow = "GOT QUESTIONS?",
        Heading = "Email Management FAQs",
        Subtitle = "Clear answers about ongoing email administration, employee onboarding/offboarding, provider compatibility and scope.",
        SearchPlaceholder = "Search management FAQs (e.g., onboarding, offboarding, providers, security)...",
        AccordionId = "emailManagementFaqAccordion",
        Categories = ["All FAQs", "Administration", "Scope & Providers"],
        Items =
        [
            new FaqEntry { Id = "em-1", Category = "Administration", Question = "What is business email management?", Answer = "Business email management is the administration of email accounts, users, access, and supported settings. It helps keep your business email environment organized as your team and requirements change." },
            new FaqEntry { Id = "em-2", Category = "Administration", Question = "Can you manage email accounts for new employees?", Answer = "We can assist with account setup and related tasks supported by your email provider and included in your agreed service scope." },
            new FaqEntry { Id = "em-3", Category = "Administration", Question = "Can you remove access when an employee leaves?", Answer = "We can help with approved account and access changes, subject to your provider's controls and your organization's authorization process." },
            new FaqEntry { Id = "em-4", Category = "Scope & Providers", Question = "Do you support all email providers?", Answer = "The tasks available depend on the provider and account type. Tell us which email service you use, and we'll confirm what we can support." },
            new FaqEntry { Id = "em-5", Category = "Scope & Providers", Question = "Is email management the same as email migration?", Answer = "No. Email management covers ongoing administration of your email environment. Email migration is the process of moving email data from one provider or system to another." },
            new FaqEntry { Id = "em-6", Category = "Scope & Providers", Question = "Do I need to change my email provider?", Answer = "Not necessarily. We can review your existing email setup and confirm whether the management tasks you need can be supported on your current platform." },
            new FaqEntry { Id = "em-7", Category = "Administration", Question = "Can you manage email security?", Answer = "We can assist with supported account and configuration tasks. Security features and controls vary by provider, and any security-related work will be confirmed as part of your service scope." }
        ]
    };

    private static string GenerateReferenceCode()
    {
        var randomDigits = RandomNumberGenerator.GetInt32(1000, 9999);
        return $"MGT-{DateTime.UtcNow:yyyyMMdd}-{randomDigits}";
    }
}
