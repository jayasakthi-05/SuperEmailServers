using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace SuperEmailServers.Mvc.Models;

/// <summary>
/// ViewModel for the common /EmailServiceEnquiry contact/enquiry form.
/// Note: Package price is resolved exclusively server-side and migration fields are kept separate on /email-migration.
/// </summary>
public class EmailServiceEnquiryViewModel
{
    [Required(ErrorMessage = "Please enter your full name.")]
    [StringLength(120, ErrorMessage = "Full name cannot exceed 120 characters.")]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    [StringLength(150, ErrorMessage = "Company name cannot exceed 150 characters.")]
    [Display(Name = "Company Name")]
    public string? CompanyName { get; set; }

    [Required(ErrorMessage = "Please enter your email address.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    [StringLength(180)]
    [Display(Name = "Email")]
    public string BusinessEmail { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter your phone number.")]
    [RegularExpression(@"^[+\d\s\-()]{7,25}$", ErrorMessage = "Please enter a valid phone number (7 to 25 digits/characters).")]
    [Display(Name = "Phone Number")]
    public string ContactNumber { get; set; } = string.Empty;

    [StringLength(100)]
    [Display(Name = "Country")]
    public string? Country { get; set; } = "India";

    [Required(ErrorMessage = "Please select an email service.")]
    [Display(Name = "Selected Email Service")]
    public string SelectedServiceSlug { get; set; } = "email-server";

    [Display(Name = "Selected Pricing Package")]
    public string? SelectedPackageSlug { get; set; }

    [Range(1, 100000, ErrorMessage = "Please enter at least 1 mailbox.")]
    [Display(Name = "Number of Mailboxes Required")]
    public int? MailboxesRequired { get; set; } = 10;

    // Hybrid Email split-domain form fields
    [Display(Name = "Enter Number of Mailboxes")]
    public int? PrimaryMailboxes { get; set; } = 10;

    [Display(Name = "Choice of your Second Email Service")]
    public string? SecondaryServiceSlug { get; set; } = "business-email";

    [Display(Name = "Enter Number of Mailboxes")]
    public int? SecondaryMailboxes { get; set; } = 10;

    // Server-resolved read-only display fields (not bound/trusted on POST)
    [ValidateNever]
    public string ResolvedServiceName { get; set; } = string.Empty;
    [ValidateNever]
    public string ResolvedPackageName { get; set; } = string.Empty;
    [ValidateNever]
    public string ResolvedPackagePrice { get; set; } = string.Empty;
    [ValidateNever]
    public string ResolvedPackageUsdPrice { get; set; } = string.Empty;
    [ValidateNever]
    public string ResolvedBillingPeriod { get; set; } = string.Empty;
    [ValidateNever]
    public string ResolvedInclusionBadge { get; set; } = string.Empty;

    [StringLength(2000, ErrorMessage = "Message cannot exceed 2000 characters.")]
    [Display(Name = "Message")]
    public string? AdditionalRequirements { get; set; }

    [Display(Name = "Consent")]
    public bool ConsentAccepted { get; set; }

    public string? ReturnUrl { get; set; }

    public bool HasPreselectedSolution { get; set; }

    [ValidateNever]
    public IReadOnlyList<EmailServiceOffering> AvailableServices { get; set; } = [];

    public bool IsSubmittedSuccessfully { get; set; }
    public string? ReferenceCode { get; set; }
    public string? StatusMessage { get; set; }
}
