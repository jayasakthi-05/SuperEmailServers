using System.Globalization;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using SuperEmailServers.Mvc.Data;
using SuperEmailServers.Mvc.Models;
using SuperEmailServers.Mvc.Services;

namespace SuperEmailServers.Mvc.Controllers;

public class EmailServiceEnquiryController : Controller
{
    private static readonly string[] AllowedHybridSecondarySlugs =
    [
        "business-email",
        "titan-business-email",
        "enterprise-email",
        "microsoft-365",
        "zoho-mail"
    ];

    private readonly IEmailCatalogService _catalog;
    private readonly ApplicationDbContext _db;
    private readonly IEmailNotificationService _notifier;
    private readonly ILogger<EmailServiceEnquiryController> _logger;

    public EmailServiceEnquiryController(
        IEmailCatalogService catalog,
        ApplicationDbContext db,
        IEmailNotificationService notifier,
        ILogger<EmailServiceEnquiryController> logger)
    {
        _catalog = catalog;
        _db = db;
        _notifier = notifier;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult Index(string? service, string? package, int? mailboxes, string? billing)
    {
        var vm = BuildViewModel(service, package, mailboxes, billing);

        if (TempData["EnquirySuccess"] as bool? == true)
        {
            vm.IsSubmittedSuccessfully = true;
            vm.ReferenceCode = TempData["EnquiryRef"]?.ToString();
            vm.StatusMessage = TempData["EnquiryMessage"]?.ToString();
        }

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(EmailServiceEnquiryViewModel model, CancellationToken cancellationToken)
    {
        // Always resolve trusted service & package strictly server-side; never trust client-submitted price.
        var trustedService = _catalog.GetOfferingBySlug(model.SelectedServiceSlug);
        if (trustedService is null)
        {
            ModelState.AddModelError(nameof(model.SelectedServiceSlug), "The selected email service is not valid.");
        }

        var isHybrid = trustedService is not null && string.Equals(trustedService.Slug, "hybrid-email", StringComparison.OrdinalIgnoreCase);

        var (cleanPackageSlug, isYearlySelected) = ParsePackageSelection(model.SelectedPackageSlug);
        var trustedPackage = trustedService is not null
            ? (string.IsNullOrWhiteSpace(cleanPackageSlug)
                ? trustedService.Packages.First()
                : _catalog.GetPackageBySlug(trustedService.Slug, cleanPackageSlug))
            : null;

        if (trustedService is not null && !string.IsNullOrWhiteSpace(cleanPackageSlug) && trustedPackage is null)
        {
            ModelState.AddModelError(nameof(model.SelectedPackageSlug), "The selected pricing package is invalid or does not belong to the chosen service.");
        }

        EmailServiceOffering? hybridSecondaryService = null;
        if (isHybrid)
        {
            if (model.PrimaryMailboxes is null or < 1 or > 100000)
            {
                ModelState.AddModelError(nameof(model.PrimaryMailboxes), "Please enter at least 1 Google Workspace mailbox.");
            }

            if (string.IsNullOrWhiteSpace(model.SecondaryServiceSlug) ||
                !AllowedHybridSecondarySlugs.Contains(model.SecondaryServiceSlug, StringComparer.OrdinalIgnoreCase))
            {
                ModelState.AddModelError(nameof(model.SecondaryServiceSlug), "Please select a valid second email service.");
            }
            else
            {
                hybridSecondaryService = _catalog.GetOfferingBySlug(model.SecondaryServiceSlug);
            }

            if (model.SecondaryMailboxes is null or < 1 or > 100000)
            {
                ModelState.AddModelError(nameof(model.SecondaryMailboxes), "Please enter at least 1 mailbox for the second email service.");
            }
        }

        if (!ModelState.IsValid || trustedService is null || trustedPackage is null || (isHybrid && hybridSecondaryService is null))
        {
            PopulateReferenceData(model, trustedService, trustedPackage);
            return View(model);
        }

        var selectedPkgName = trustedPackage.Name;
        var verifiedPrice = trustedPackage.PriceDisplay;
        var isCustomPackage = trustedPackage.PriceDisplay.Contains("Custom", StringComparison.OrdinalIgnoreCase);
        if (!isHybrid && !isCustomPackage)
        {
            var monthlyRate = ParseMonthlyRate(trustedPackage.PriceDisplay);
            if (isYearlySelected && monthlyRate > 0m)
            {
                var annualMonths = trustedService.AnnualBillingMonths > 0 ? trustedService.AnnualBillingMonths : 10;
                var yearlyTotal = Math.Round(monthlyRate * annualMonths);
                selectedPkgName = $"{trustedPackage.Name} (Yearly)";
                verifiedPrice = $"₹{yearlyTotal.ToString("N0", CultureInfo.GetCultureInfo("en-IN"))} / year";
            }
            else
            {
                selectedPkgName = $"{trustedPackage.Name} (Monthly)";
            }
        }
        var existingProvider = "Not Applicable";
        string? otherProvider = null;
        var totalMailboxes = model.MailboxesRequired;

        if (isHybrid && hybridSecondaryService is not null)
        {
            var gw = _catalog.GetOfferingBySlug("google-workspace");
            var gwPlan = gw?.Packages.FirstOrDefault();
            var gwMonths = gw?.AnnualBillingMonths > 0 ? gw.AnnualBillingMonths : 12;
            var gwYearlyPerSeat = ParseMonthlyRate(gwPlan?.PriceDisplay) * gwMonths;
            var gwTotalYearly = gwYearlyPerSeat * (model.PrimaryMailboxes ?? 1);

            var secPlan = hybridSecondaryService.Packages
                .OrderBy(p => { var r = ParseMonthlyRate(p.PriceDisplay); return r > 0 ? r : decimal.MaxValue; })
                .FirstOrDefault();
            var secMonths = hybridSecondaryService.AnnualBillingMonths > 0 ? hybridSecondaryService.AnnualBillingMonths : 10;
            var secYearlyPerSeat = ParseMonthlyRate(secPlan?.PriceDisplay) * secMonths;
            var secTotalYearly = secYearlyPerSeat * (model.SecondaryMailboxes ?? 1);

            selectedPkgName = $"Google Workspace ({model.PrimaryMailboxes}) + {hybridSecondaryService.Name} ({model.SecondaryMailboxes})";
            if (selectedPkgName.Length > 120) selectedPkgName = selectedPkgName[..120];

            verifiedPrice = $"GW: ₹{Math.Round(gwTotalYearly).ToString("N0", CultureInfo.InvariantCulture)}/yr + {hybridSecondaryService.Name}: ₹{Math.Round(secTotalYearly).ToString("N0", CultureInfo.InvariantCulture)}/yr";
            if (verifiedPrice.Length > 120) verifiedPrice = verifiedPrice[..120];

            existingProvider = $"Google Workspace + {hybridSecondaryService.Name}";
            otherProvider = hybridSecondaryService.Name;
            totalMailboxes = (model.PrimaryMailboxes ?? 0) + (model.SecondaryMailboxes ?? 0);
        }

        var referenceCode = GenerateReferenceCode();
        var entity = new EmailServiceEnquiry
        {
            ReferenceCode = referenceCode,
            FullName = model.FullName.Trim(),
            CompanyName = string.IsNullOrWhiteSpace(model.CompanyName) ? "Not Specified" : model.CompanyName.Trim(),
            BusinessEmail = model.BusinessEmail.Trim(),
            ContactNumber = model.ContactNumber.Trim(),
            Country = string.IsNullOrWhiteSpace(model.Country) ? "India" : model.Country.Trim(),
            SelectedServiceSlug = trustedService.Slug,
            SelectedServiceName = trustedService.Name,
            SelectedPackageSlug = trustedPackage.Slug,
            SelectedPackageName = selectedPkgName,
            VerifiedPackagePrice = verifiedPrice,
            ExistingEmailProvider = existingProvider,
            OtherEmailProvider = otherProvider,
            AccountsToMigrate = totalMailboxes,
            AdditionalRequirements = model.AdditionalRequirements?.Trim(),
            ConsentAccepted = model.ConsentAccepted,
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
            _logger.LogError(ex, "Failed to persist EmailServiceEnquiry for {Email}", model.BusinessEmail);
            ModelState.AddModelError(string.Empty, "We could not save your enquiry right now. Please try again.");
            PopulateReferenceData(model, trustedService, trustedPackage);
            return View(model);
        }

        var emailSent = await _notifier.TrySendEnquiryNotificationAsync(entity, cancellationToken);

        TempData["EnquirySuccess"] = true;
        TempData["EnquiryRef"] = referenceCode;
        TempData["EnquiryMessage"] = emailSent
            ? $"Your enquiry for {trustedService.Name} ({selectedPkgName}) has been saved and forwarded to our email team."
            : $"Your enquiry for {trustedService.Name} ({selectedPkgName}) has been securely recorded. Our email team will review your reference and contact you shortly.";

        if (!string.IsNullOrWhiteSpace(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
        {
            return Redirect($"{model.ReturnUrl}#contact-enquiry");
        }

        var redirectBilling = !isHybrid && !isCustomPackage && isYearlySelected ? "yearly" : "monthly";
        return RedirectToAction(nameof(Index), null, new { service = trustedService.Slug, package = trustedPackage.Slug, billing = redirectBilling }, "contact-form");
    }

    internal static EmailServiceEnquiryViewModel BuildEmbeddedViewModel(
        IEmailCatalogService catalog,
        string serviceSlug,
        bool? isSubmitted,
        string? referenceCode,
        string? statusMessage,
        string returnUrl)
    {
        var selectedService = catalog.GetOfferingBySlug(serviceSlug) ?? catalog.GetEmailServerOffering();
        var firstPackage = selectedService.Packages.FirstOrDefault();
        var isServerRoot = string.Equals(selectedService.Slug, "email-server", StringComparison.OrdinalIgnoreCase);

        return new EmailServiceEnquiryViewModel
        {
            SelectedServiceSlug = selectedService.Slug,
            SelectedPackageSlug = firstPackage?.Slug,
            MailboxesRequired = isServerRoot ? 1 : 10,
            ReturnUrl = returnUrl,
            HasPreselectedSolution = true,
            AvailableServices = isServerRoot ? [selectedService] : catalog.GetAllOfferings(),
            ResolvedServiceName = selectedService.Name,
            ResolvedPackageName = firstPackage?.Name ?? string.Empty,
            ResolvedPackagePrice = firstPackage?.PriceDisplay ?? string.Empty,
            ResolvedPackageUsdPrice = firstPackage?.UsdPriceDisplay ?? firstPackage?.PriceDisplay ?? string.Empty,
            ResolvedBillingPeriod = firstPackage?.BillingPeriod ?? string.Empty,
            ResolvedInclusionBadge = firstPackage?.PlanInclusionBadge ?? string.Empty,
            IsSubmittedSuccessfully = isSubmitted == true,
            ReferenceCode = referenceCode,
            StatusMessage = statusMessage
        };
    }

    private EmailServiceEnquiryViewModel BuildViewModel(string? serviceSlug, string? packageSlug, int? mailboxes = null, string? billing = null)
    {
        var hasPreselected = !string.IsNullOrWhiteSpace(serviceSlug) || !string.IsNullOrWhiteSpace(packageSlug);
        var (cleanPackageSlug, isYearlyFromSlug) = ParsePackageSelection(packageSlug);
        var selectedService = _catalog.GetOfferingBySlug(serviceSlug) ?? _catalog.GetEmailServerOffering();
        var selectedPackage = _catalog.GetPackageBySlug(selectedService.Slug, cleanPackageSlug)
            ?? selectedService.Packages.FirstOrDefault();

        var isCustom = selectedPackage?.PriceDisplay.Contains("Custom", StringComparison.OrdinalIgnoreCase) == true;
        var isYearly = hasPreselected && !isCustom && (isYearlyFromSlug || string.Equals(billing, "yearly", StringComparison.OrdinalIgnoreCase));
        var selectedOptionValue = selectedPackage is null
            ? null
            : (isYearly ? $"{selectedPackage.Slug}::yearly" : selectedPackage.Slug);

        var vm = new EmailServiceEnquiryViewModel
        {
            SelectedServiceSlug = selectedService.Slug,
            SelectedPackageSlug = selectedOptionValue,
            MailboxesRequired = mailboxes is >= 1 and <= 10000 ? mailboxes : 10,
            HasPreselectedSolution = hasPreselected
        };

        PopulateReferenceData(vm, selectedService, selectedPackage);
        return vm;
    }

    private static (string CleanSlug, bool IsYearly) ParsePackageSelection(string? rawValue)
    {
        if (string.IsNullOrWhiteSpace(rawValue))
            return (string.Empty, false);

        const string yearlySuffix = "::yearly";
        if (rawValue.EndsWith(yearlySuffix, StringComparison.OrdinalIgnoreCase))
            return (rawValue[..^yearlySuffix.Length], true);

        return (rawValue, false);
    }

    private void PopulateReferenceData(
        EmailServiceEnquiryViewModel vm,
        EmailServiceOffering? trustedService,
        EmailPackagePlan? trustedPackage)
    {
        var fallbackService = trustedService ?? _catalog.GetEmailServerOffering();
        var fallbackPackage = trustedPackage ?? fallbackService.Packages.FirstOrDefault();

        vm.AvailableServices = _catalog.GetAllOfferings();
        vm.ResolvedServiceName = fallbackService.Name;
        vm.ResolvedPackageName = fallbackPackage?.Name ?? string.Empty;
        vm.ResolvedPackagePrice = fallbackPackage?.PriceDisplay ?? string.Empty;
        vm.ResolvedPackageUsdPrice = fallbackPackage?.UsdPriceDisplay ?? fallbackPackage?.PriceDisplay ?? string.Empty;
        vm.ResolvedBillingPeriod = fallbackPackage?.BillingPeriod ?? string.Empty;
        vm.ResolvedInclusionBadge = fallbackPackage?.PlanInclusionBadge ?? string.Empty;
    }

    private static decimal ParseMonthlyRate(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw) || raw.Contains("Custom", StringComparison.OrdinalIgnoreCase))
            return 0m;

        var m = Regex.Match(raw.Replace(",", ""), @"\d+(?:\.\d+)?");
        return m.Success && decimal.TryParse(m.Value, NumberStyles.Any, CultureInfo.InvariantCulture, out var val)
            ? val
            : 0m;
    }

    private static string GenerateReferenceCode()
    {
        var randomDigits = RandomNumberGenerator.GetInt32(1000, 9999);
        return $"SES-{DateTime.UtcNow:yyyyMMdd}-{randomDigits}";
    }
}
