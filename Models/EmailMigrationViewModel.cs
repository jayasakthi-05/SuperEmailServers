using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace SuperEmailServers.Mvc.Models;

/// <summary>
/// ViewModel for the dedicated /email-migration page and migration enquiry form.
/// </summary>
public class EmailMigrationViewModel
{
    [Required(ErrorMessage = "Please enter your full name.")]
    [StringLength(120)]
    [Display(Name = "Full name")]
    public string FullName { get; set; } = string.Empty;

    [StringLength(150)]
    [Display(Name = "Company")]
    public string? CompanyName { get; set; }

    [Required(ErrorMessage = "Please enter your email address.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    [StringLength(180)]
    [Display(Name = "Email")]
    public string BusinessEmail { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter your phone number.")]
    [RegularExpression(@"^[+\d\s\-()]{7,25}$", ErrorMessage = "Please enter a valid phone number.")]
    [Display(Name = "Phone")]
    public string ContactNumber { get; set; } = string.Empty;

    [StringLength(100)]
    [Display(Name = "Country")]
    public string? Country { get; set; }

    [Required(ErrorMessage = "Please select your current email provider.")]
    [Display(Name = "Current Email Provider")]
    public string CurrentEmailProvider { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please select the email service you want to move to.")]
    [Display(Name = "Email Service You Want to Move To")]
    public string DestinationEmailService { get; set; } = string.Empty;

    [Range(1, 100000, ErrorMessage = "Please enter at least 1 email account.")]
    [Display(Name = "Number of Email Accounts")]
    public int? NumberOfEmailAccounts { get; set; }

    [Required(ErrorMessage = "Please select your mailbox count range.")]
    [Display(Name = "Number of Mailboxes")]
    public string MailboxTier { get; set; } = "1-10 Mailboxes : Rs. 5,000";

    [ValidateNever]
    public IReadOnlyList<string> MailboxTierOptions { get; set; } = [];

    [StringLength(80)]
    [Display(Name = "Approximate Email Data Size")]
    public string? ApproximateDataSize { get; set; }

    [Display(Name = "What would you like to migrate?")]
    public List<string> SelectedDataTypes { get; set; } = ["Email messages", "Folders"];

    [StringLength(120)]
    [Display(Name = "Preferred Migration Schedule")]
    public string? PreferredSchedule { get; set; }

    [StringLength(2000)]
    [Display(Name = "Additional Requirements / Message")]
    public string? AdditionalRequirements { get; set; }

    [Display(Name = "Consent")]
    public bool ConsentAccepted { get; set; }

    [ValidateNever]
    public IReadOnlyList<string> CurrentProviderOptions { get; set; } = [];
    [ValidateNever]
    public IReadOnlyList<string> DestinationServiceOptions { get; set; } = [];
    [ValidateNever]
    public IReadOnlyList<string> DataSizeOptions { get; set; } = [];
    [ValidateNever]
    public IReadOnlyList<string> DataTypeOptions { get; set; } = [];
    [ValidateNever]
    public IReadOnlyList<string> ScheduleOptions { get; set; } = [];
    [ValidateNever]
    public FaqSectionViewModel? FaqSection { get; set; }

    public bool IsSubmittedSuccessfully { get; set; }
    public string? ReferenceCode { get; set; }
    public string? StatusMessage { get; set; }
}
