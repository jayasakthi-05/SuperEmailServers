using System.Net;
using System.Net.Mail;
using SuperEmailServers.Mvc.Models;

namespace SuperEmailServers.Mvc.Services;

/// <summary>
/// Optional SMTP notification sender for saved enquiries.
/// Only attempts delivery when Smtp:Host and Smtp:ToEmail are configured.
/// </summary>
public interface IEmailNotificationService
{
    Task<bool> TrySendEnquiryNotificationAsync(EmailServiceEnquiry enquiry, CancellationToken cancellationToken = default);
}

public class SmtpEmailNotificationService : IEmailNotificationService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<SmtpEmailNotificationService> _logger;

    public SmtpEmailNotificationService(IConfiguration configuration, ILogger<SmtpEmailNotificationService> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<bool> TrySendEnquiryNotificationAsync(EmailServiceEnquiry enquiry, CancellationToken cancellationToken = default)
    {
        var host = _configuration["Smtp:Host"];
        var toEmail = _configuration["Smtp:ToEmail"];
        if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(toEmail))
        {
            _logger.LogInformation("SMTP not configured; enquiry {ReferenceCode} persisted to database only.", enquiry.ReferenceCode);
            return false;
        }

        try
        {
            var port = _configuration.GetValue<int?>("Smtp:Port") ?? 587;
            var enableSsl = _configuration.GetValue<bool?>("Smtp:EnableSsl") ?? true;
            var username = _configuration["Smtp:Username"];
            var password = _configuration["Smtp:Password"];
            var fromEmail = _configuration["Smtp:FromEmail"];
            if (string.IsNullOrWhiteSpace(fromEmail))
            {
                fromEmail = username ?? toEmail;
            }

            using var client = new SmtpClient(host, port) { EnableSsl = enableSsl };
            if (!string.IsNullOrWhiteSpace(username))
            {
                client.Credentials = new NetworkCredential(username, password);
            }

            var body = $"""
                New Email Service Enquiry ({enquiry.ReferenceCode})

                Customer: {enquiry.FullName} ({enquiry.CompanyName})
                Email: {enquiry.BusinessEmail}
                Phone: {enquiry.ContactNumber}
                Country: {enquiry.Country}

                Selected Service: {enquiry.SelectedServiceName}
                Selected Package: {enquiry.SelectedPackageName}
                Verified Price Status: {enquiry.VerifiedPackagePrice}

                Existing Provider: {enquiry.ExistingEmailProvider}
                Other Provider: {enquiry.OtherEmailProvider ?? "N/A"}
                Accounts to Migrate: {enquiry.AccountsToMigrate?.ToString() ?? "Not specified"}

                Requirements:
                {enquiry.AdditionalRequirements ?? "None"}
                """;

            using var message = new MailMessage(fromEmail, toEmail)
            {
                Subject = $"[SuperEmailServers] Enquiry {enquiry.ReferenceCode} - {enquiry.SelectedServiceName}",
                Body = body
            };

            await client.SendMailAsync(message, cancellationToken);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "SMTP notification failed for enquiry {ReferenceCode}; database record was preserved.", enquiry.ReferenceCode);
            return false;
        }
    }
}
