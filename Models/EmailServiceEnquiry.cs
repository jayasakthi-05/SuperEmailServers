using System.ComponentModel.DataAnnotations;

namespace SuperEmailServers.Mvc.Models;

/// <summary>
/// Persistent database entity storing verified email service enquiries.
/// </summary>
public class EmailServiceEnquiry
{
    public int Id { get; set; }

    [Required, MaxLength(40)]
    public string ReferenceCode { get; set; } = string.Empty;

    [Required, MaxLength(120)]
    public string FullName { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string CompanyName { get; set; } = string.Empty;

    [Required, MaxLength(180)]
    public string BusinessEmail { get; set; } = string.Empty;

    [Required, MaxLength(40)]
    public string ContactNumber { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Country { get; set; } = string.Empty;

    [Required, MaxLength(80)]
    public string SelectedServiceSlug { get; set; } = string.Empty;

    [Required, MaxLength(120)]
    public string SelectedServiceName { get; set; } = string.Empty;

    [Required, MaxLength(80)]
    public string SelectedPackageSlug { get; set; } = string.Empty;

    [Required, MaxLength(120)]
    public string SelectedPackageName { get; set; } = string.Empty;

    [Required, MaxLength(120)]
    public string VerifiedPackagePrice { get; set; } = string.Empty;

    [Required, MaxLength(120)]
    public string ExistingEmailProvider { get; set; } = string.Empty;

    [MaxLength(150)]
    public string? OtherEmailProvider { get; set; }

    public int? AccountsToMigrate { get; set; }

    [MaxLength(2000)]
    public string? AdditionalRequirements { get; set; }

    public bool ConsentAccepted { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    [MaxLength(64)]
    public string? ClientIpAddress { get; set; }
}
