using System.ComponentModel.DataAnnotations;

namespace SuperEmailServers.Mvc.Models;

/// <summary>
/// Persistent database entity storing dedicated email migration enquiries.
/// </summary>
public class EmailMigrationEnquiry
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

    [Required, MaxLength(120)]
    public string CurrentEmailProvider { get; set; } = string.Empty;

    [Required, MaxLength(120)]
    public string DestinationEmailService { get; set; } = string.Empty;

    public int? NumberOfEmailAccounts { get; set; }

    [MaxLength(80)]
    public string? ApproximateDataSize { get; set; }

    [MaxLength(300)]
    public string DataToMigrate { get; set; } = string.Empty;

    [MaxLength(120)]
    public string? PreferredSchedule { get; set; }

    [MaxLength(2000)]
    public string? AdditionalRequirements { get; set; }

    public bool ConsentAccepted { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    [MaxLength(64)]
    public string? ClientIpAddress { get; set; }
}
