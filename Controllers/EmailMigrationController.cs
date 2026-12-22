using System.Security.Cryptography;
using Microsoft.AspNetCore.Mvc;
using SuperEmailServers.Mvc.Data;
using SuperEmailServers.Mvc.Models;
using SuperEmailServers.Mvc.Services;

namespace SuperEmailServers.Mvc.Controllers;

public class EmailMigrationController : Controller
{
    private static readonly IReadOnlyList<string> DestinationOptions =
    [
        "Email Server",
        "Hybrid Email",
        "Business Email",
        "Titan Business Email",
        "Enterprise Email",
        "Google Workspace",
        "Microsoft 365",
        "Zoho Mail",
        "CELEXSA Email",
        "Not Sure / Need Recommendation"
    ];

    private static readonly IReadOnlyList<string> DataSizes =
    [
        "Under 10 GB",
        "10 GB – 50 GB",
        "50 GB – 200 GB",
        "200 GB – 500 GB",
        "500 GB+",
        "Not Sure"
    ];

    private static readonly IReadOnlyList<string> MigrationDataTypes =
    [
        "Email messages",
        "Folders",
        "Contacts",
        "Calendars",
        "Other"
    ];

    private static readonly IReadOnlyList<string> ScheduleChoices =
    [
        "As soon as possible",
        "Within 1 – 2 weeks",
        "Weekend changeover window",
        "Planned future date / flexible"
    ];

    private static readonly IReadOnlyDictionary<string, int> MailboxTierCounts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
    {
        ["1-10 Mailboxes : Rs. 5,000"] = 10,
        ["10-25 Mailboxes : Rs. 7,500"] = 25,
        ["10-50 Mailboxes : Rs. 10,000"] = 50,
        ["50+ Mailboxes : Rs. 15,000"] = 51
    };

    private readonly IEmailCatalogService _catalog;
    private readonly ApplicationDbContext _db;
    private readonly ILogger<EmailMigrationController> _logger;

    public EmailMigrationController(
        IEmailCatalogService catalog,
        ApplicationDbContext db,
        ILogger<EmailMigrationController> logger)
    {
        _catalog = catalog;
        _db = db;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult Index()
    {
        var vm = new EmailMigrationViewModel();
        PopulateReferenceData(vm);

        if (TempData["MigrationSuccess"] as bool? == true)
        {
            vm.IsSubmittedSuccessfully = true;
            vm.ReferenceCode = TempData["MigrationRef"]?.ToString();
            vm.StatusMessage = TempData["MigrationMessage"]?.ToString();
        }

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(EmailMigrationViewModel model, CancellationToken cancellationToken)
    {
        if (!_catalog.GetExistingProviderOptions().Contains(model.CurrentEmailProvider))
        {
            ModelState.AddModelError(nameof(model.CurrentEmailProvider), "Please select a valid current email provider.");
        }

        if (!DestinationOptions.Contains(model.DestinationEmailService))
        {
            ModelState.AddModelError(nameof(model.DestinationEmailService), "Please select a valid destination email service.");
        }

        if (string.IsNullOrWhiteSpace(model.MailboxTier) || !MailboxTierCounts.TryGetValue(model.MailboxTier, out var mappedAccountCount))
        {
            ModelState.AddModelError(nameof(model.MailboxTier), "Please select a valid mailbox range.");
            mappedAccountCount = model.NumberOfEmailAccounts ?? 10;
        }

        if (!ModelState.IsValid)
        {
            PopulateReferenceData(model);
            return View(model);
        }

        var selectedTypes = model.SelectedDataTypes?
            .Where(t => MigrationDataTypes.Contains(t))
            .Distinct()
            .ToList() ?? [];

        var tierNote = $"[Mailbox Package: {model.MailboxTier}]";
        var combinedNotes = string.IsNullOrWhiteSpace(model.AdditionalRequirements)
            ? tierNote
            : $"{tierNote} {model.AdditionalRequirements.Trim()}";
        if (combinedNotes.Length > 2000) combinedNotes = combinedNotes[..2000];

        var referenceCode = $"SES-MIG-{DateTime.UtcNow:yyyyMMdd}-{RandomNumberGenerator.GetInt32(1000, 9999)}";
        var entity = new EmailMigrationEnquiry
        {
            ReferenceCode = referenceCode,
            FullName = model.FullName.Trim(),
            CompanyName = string.IsNullOrWhiteSpace(model.CompanyName) ? "Not Specified" : model.CompanyName.Trim(),
            BusinessEmail = model.BusinessEmail.Trim(),
            ContactNumber = model.ContactNumber.Trim(),
            Country = string.IsNullOrWhiteSpace(model.Country) ? "India" : model.Country.Trim(),
            CurrentEmailProvider = model.CurrentEmailProvider.Trim(),
            DestinationEmailService = model.DestinationEmailService.Trim(),
            NumberOfEmailAccounts = mappedAccountCount,
            ApproximateDataSize = model.ApproximateDataSize?.Trim(),
            DataToMigrate = selectedTypes.Count > 0 ? string.Join(", ", selectedTypes) : "Not specified",
            PreferredSchedule = model.PreferredSchedule?.Trim(),
            AdditionalRequirements = combinedNotes,
            ConsentAccepted = model.ConsentAccepted,
            CreatedAtUtc = DateTime.UtcNow,
            ClientIpAddress = HttpContext.Connection.RemoteIpAddress?.ToString()
        };

        try
        {
            _db.EmailMigrationEnquiries.Add(entity);
            await _db.SaveChangesAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to save EmailMigrationEnquiry for {Email}", model.BusinessEmail);
            ModelState.AddModelError(string.Empty, "Unable to save your migration request right now. Please try again.");
            PopulateReferenceData(model);
            return View(model);
        }

        TempData["MigrationSuccess"] = true;
        TempData["MigrationRef"] = referenceCode;
        TempData["MigrationMessage"] = "Thank you for your enquiry. Our team will review the details you provided and contact you to discuss your email migration requirements.";

        return Redirect($"{Url.Action(nameof(Index))}#migration-form");
    }

    private void PopulateReferenceData(EmailMigrationViewModel vm)
    {
        vm.CurrentProviderOptions = _catalog.GetExistingProviderOptions();
        vm.DestinationServiceOptions = DestinationOptions;
        vm.MailboxTierOptions = MailboxTierCounts.Keys.ToList();
        vm.DataSizeOptions = DataSizes;
        vm.DataTypeOptions = MigrationDataTypes;
        vm.ScheduleOptions = ScheduleChoices;
        vm.FaqSection = BuildMigrationFaqSection();
    }

    private static FaqSectionViewModel BuildMigrationFaqSection() => new()
    {
        Eyebrow = "GOT QUESTIONS?",
        Heading = "Email Migration FAQs",
        Subtitle = "Answers about downtime planning, timelines, supported providers, contacts, calendars and migration quotes.",
        SearchPlaceholder = "Search migration FAQs (e.g., timeline, folders, contacts, passwords)...",
        AccordionId = "emailMigrationFaqAccordion",
        Categories = ["All FAQs", "Process & Timeline", "Data & Access", "Pricing & Support"],
        Items =
        [
            new FaqEntry { Id = "mig-1", Category = "Process & Timeline", Question = "Will my business email stop working during migration?", Answer = "The impact depends on your current provider, destination service, and changeover method. We'll review your setup and plan the transition with you. Some changes may require a scheduled changeover or a brief period of adjustment." },
            new FaqEntry { Id = "mig-2", Category = "Process & Timeline", Question = "How long does email migration take?", Answer = "The timeline depends on the number of mailboxes, data volume, provider compatibility, and required setup. We'll provide an estimated schedule after reviewing your requirements." },
            new FaqEntry { Id = "mig-3", Category = "Process & Timeline", Question = "Can you migrate email from my current provider?", Answer = "We can assess migrations from many business email platforms. Share your current provider and destination service so we can confirm compatibility and the available approach." },
            new FaqEntry { Id = "mig-4", Category = "Data & Access", Question = "Will my old emails and folders be transferred?", Answer = "Supported messages and folders can be included in the agreed migration scope. The exact data that can be transferred depends on your current and destination platforms." },
            new FaqEntry { Id = "mig-5", Category = "Data & Access", Question = "Can contacts and calendars be migrated too?", Answer = "Contacts and calendars may be transferable when supported by both platforms and the selected migration method. We'll confirm this during the assessment." },
            new FaqEntry { Id = "mig-6", Category = "Data & Access", Question = "Do I need to provide my email passwords?", Answer = "Migration may require authorized access to the source and destination environments. We'll explain the access requirements and the appropriate process before work begins." },
            new FaqEntry { Id = "mig-7", Category = "Data & Access", Question = "Can I move email for multiple users at once?", Answer = "Yes, we can assess multi-mailbox migrations. The plan will depend on your number of users, current setup, destination service, and schedule." },
            new FaqEntry { Id = "mig-8", Category = "Pricing & Support", Question = "What happens if an issue is found after migration?", Answer = "We'll help review migration-related issues identified within the agreed support scope and explain the next steps." },
            new FaqEntry { Id = "mig-9", Category = "Pricing & Support", Question = "Do you provide a fixed migration price?", Answer = "We provide a quote based on your migration requirements and confirmed scope. The price may vary depending on the number of mailboxes, data volume, platforms, and additional work required." }
        ]
    };
}
