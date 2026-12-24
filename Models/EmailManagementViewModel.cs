using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace SuperEmailServers.Mvc.Models;

/// <summary>
/// View model for the Email Management page including FAQs and the Managed Email Onboarding request form.
/// </summary>
public class EmailManagementViewModel
{
    [ValidateNever]
    public FaqSectionViewModel FaqSection { get; set; } = new()
    {
        Categories = Array.Empty<string>(),
        Items = Array.Empty<FaqEntry>()
    };

    [Required(ErrorMessage = "Please enter your full name.")]
    [MaxLength(120)]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter your email address.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    [MaxLength(180)]
    [Display(Name = "Email")]
    public string BusinessEmail { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please enter your phone number.")]
    [Phone(ErrorMessage = "Please enter a valid phone number.")]
    [MaxLength(40)]
    [Display(Name = "Phone Number")]
    public string ContactNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please select your current email provider.")]
    [MaxLength(120)]
    [Display(Name = "Current Email Provider")]
    public string CurrentEmailProvider { get; set; } = "SuperEmailServers.com";

    [Required(ErrorMessage = "Please select your preferred support level.")]
    [MaxLength(60)]
    [Display(Name = "Support Level")]
    public string SupportLevel { get; set; } = string.Empty;

    [MaxLength(2000)]
    [Display(Name = "Email Environment & Admin Notes")]
    public string? WorkloadNotes { get; set; }

    public bool IsSubmittedSuccessfully { get; set; }
    public string? ReferenceCode { get; set; }
    public string? StatusMessage { get; set; }

    public IReadOnlyList<string> ProviderOptions { get; set; } = Array.Empty<string>();
    public IReadOnlyList<string> SupportLevelOptions { get; set; } = Array.Empty<string>();
}
