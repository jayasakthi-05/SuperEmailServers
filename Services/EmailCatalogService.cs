using SuperEmailServers.Mvc.Models;

namespace SuperEmailServers.Mvc.Services;

/// <summary>
/// Server-side catalog of SuperEmailServers email offerings, original category-specific
/// content, verified INR/USD benchmark pricing, and categorized non-migration FAQs.
/// </summary>
public class EmailCatalogService : IEmailCatalogService
{
    private static readonly IReadOnlyList<string> EmailServerFaqCategories =
    [
        "All FAQs",
        "General Questions",
        "Email Hosting",
        "Email Server Features",
        "Pricing and Plans",
        "Security and Support"
    ];

    private static readonly IReadOnlyList<string> ExistingProviders =
    [
        "GoDaddy Email",
        "Titan Business Email",
        "Hybrid Email",
        "Google Workspace",
        "Microsoft 365",
        "Zoho Mail",
        "Business Email Hosting",
        "Enterprise Email Hosting",
        "cPanel Email Hosting",
        "CELEXSA Email",
        "Other Email Hosting Provider",
        "I Don't Have an Existing Business Email"
    ];

    private readonly EmailServiceOffering _emailServerOffering;
    private readonly IReadOnlyList<EmailServiceOffering> _sixServices;
    private readonly Dictionary<string, EmailServiceOffering> _bySlug;

    public EmailCatalogService()
    {
        _emailServerOffering = BuildEmailServerOffering();
        _sixServices = BuildSixServiceOfferings();

        _bySlug = new Dictionary<string, EmailServiceOffering>(StringComparer.OrdinalIgnoreCase)
        {
            [_emailServerOffering.Slug] = _emailServerOffering
        };

        foreach (var svc in _sixServices)
        {
            _bySlug[svc.Slug] = svc;
        }
    }

    public EmailServiceOffering GetEmailServerOffering() => _emailServerOffering;

    public IReadOnlyList<EmailServiceOffering> GetSixServiceOfferings() => _sixServices;

    public IReadOnlyList<EmailServiceOffering> GetAllOfferings()
    {
        var list = new List<EmailServiceOffering>(1 + _sixServices.Count) { _emailServerOffering };
        list.AddRange(_sixServices);
        return list;
    }

    public EmailServiceOffering? GetOfferingBySlug(string? serviceSlug)
    {
        if (string.IsNullOrWhiteSpace(serviceSlug))
            return null;

        return _bySlug.TryGetValue(serviceSlug.Trim(), out var offering) ? offering : null;
    }

    public EmailPackagePlan? GetPackageBySlug(string? serviceSlug, string? packageSlug)
    {
        var offering = GetOfferingBySlug(serviceSlug);
        if (offering is null || string.IsNullOrWhiteSpace(packageSlug))
            return null;

        return offering.Packages.FirstOrDefault(
            p => string.Equals(p.Slug, packageSlug.Trim(), StringComparison.OrdinalIgnoreCase));
    }

    public IReadOnlyList<string> GetExistingProviderOptions() => ExistingProviders;

    public IReadOnlyList<string> GetEmailServerFaqCategories() => EmailServerFaqCategories;

    private static EmailServiceOffering BuildEmailServerOffering() => new()
    {
        Slug = "email-server",
        Name = "Email Server",
        Tagline = "Dedicated Corporate Email Server Infrastructure Built Around Your Domain.",
        ShortDescription = "Private high-capacity mail servers engineered for your organisation with dedicated NVMe storage, dedicated IPv4 addresses with verified reverse DNS (if provided) and complete domain governance.",
        OverviewHeading = "Dedicated Corporate Email Servers Built Around Your Business",
        OverviewBody = "Your organisation deserves business email infrastructure dedicated strictly to your domain—without sharing server compute or storage boundaries with unrelated tenants. SuperEmailServers provisions private corporate mail servers sized in terabytes of redundant NVMe storage, complete with dedicated IPv4 addresses with verified reverse DNS (if provided), custom domain administration, webmail and mail-client access, threat filtering and SPF, DKIM and DMARC alignment configuration.",
        BestSuitedFor = "Growing enterprises, corporate groups, multi-branch companies, privacy-sensitive industries and IT teams wanting private high-storage mail infrastructure.",
        RouteUrl = "/EmailServer",
        IconClass = "bi-envelope-at",
        LogoImagePath = "/images/logos/email-server.svg",
        HeroImagePath = "/images/email-server-hero.jpg",
        InclusionNote = "Every SuperEmailServers server deployment includes private server provisioning, dedicated IPv4 assignment with verified reverse DNS (if provided), TLS transport security, threat filtering and complete MX, SPF, DKIM and DMARC DNS configuration.",
        KeyFeatures =
        [
            "Private Dedicated Mail Server Node",
            "1 TB to 5 TB+ NVMe RAID Storage",
            "Dedicated IPv4 & Verified rDNS (If Provided)",
            "Custom Domain & Multi-Domain Control",
            "Browser Webmail Access Anywhere",
            "IMAP, POP3 & SMTP Client Access",
            "Shared Calendars & Address Books",
            "Multi-Layer Anti-Spam & Threat Filtering",
            "Attachment Virus & Phishing Screening",
            "Automated Daily Encrypted Snapshots",
            "SPF, DKIM & DMARC Alignment Configuration",
            "Guided Provisioning & Admin Console"
        ],
        Benefits =
        [
            new() { IconClass = "bi-shield-lock", Title = "Dedicated Private Infrastructure", Description = "Isolate company mail archives inside server resources dedicated to you." },
            new() { IconClass = "bi-hdd-network", Title = "Terabyte-Scale NVMe Performance", Description = "Store large mailboxes and archives on enterprise NVMe without seat limits." },
            new() { IconClass = "bi-send-check", Title = "Isolated IP Reputation", Description = "Dedicated IPv4 with verified rDNS (if provided) isolates IP reputation." },
            new() { IconClass = "bi-sliders", Title = "Unified Corporate Administration", Description = "Manage employee mailboxes, aliases, queues and quotas from one portal." },
            new() { IconClass = "bi-funnel", Title = "Proactive Inbound Threat Defense", Description = "Filter incoming spam waves, spoofing attempts and dangerous attachments." },
            new() { IconClass = "bi-arrow-repeat", Title = "Predictable Cluster Scaling", Description = "Scale smoothly from single servers to multi-node enterprise clusters." },
            new() { IconClass = "bi-lock", Title = "Enforced TLS Encryption", Description = "Secure server-to-server transfers and mail client logins with TLS/SSL." },
            new() { IconClass = "bi-activity", Title = "Mail Queue & Delivery Monitoring", Description = "Track mail flow and spot queue delays before communication is disrupted." },
            new() { IconClass = "bi-diagram-2", Title = "Redundancy & Service Continuity", Description = "Keep business email dependable with redundancy to limit component downtime." },
            new() { IconClass = "bi-cloud-arrow-up", Title = "Backup & Mailbox Recovery", Description = "Protect mailbox data with backups that reduce accidental deletion loss." },
            new() { IconClass = "bi-archive", Title = "Retention & Archive Policies", Description = "Apply retention and archive rules for tidy long-term record keeping." },
            new() { IconClass = "bi-signpost-split", Title = "Managed Mail Routing & DNS", Description = "Configure mail routing and DNS records so inbound email arrives cleanly." }
        ],
        SecurityHighlights =
        [
            new() { IconClass = "bi-shield-exclamation", Title = "Spam, Phishing & Malware Filtering", Description = "Inbound threat screening filters bulk spam, spoofing attempts and dangerous attachments before inbox delivery." },
            new() { IconClass = "bi-patch-check", Title = "Dedicated IP, PTR & DNS Authentication", Description = "Verified reverse DNS paired with SPF, DKIM and DMARC alignment protects your domain's sending reputation." },
            new() { IconClass = "bi-person-lock", Title = "Account Access & Admin Governance", Description = "Centralised password controls, mailbox quotas and role-based portal management keep teams secure." }
        ],
        TechSpecs =
        [
            new() { IconClass = "bi-hdd-network", Title = "NVMe RAID Arrays", Description = "1 TB – 5 TB+ Storage" },
            new() { IconClass = "bi-lock", Title = "TLS Transport", Description = "End-to-End SSL/TLS Flow" },
            new() { IconClass = "bi-cloud-check", Title = "Off-Site Backups", Description = "Daily Snapshot Recovery" },
            new() { IconClass = "bi-activity", Title = "Queue Monitoring", Description = "Early Delivery Alerts" },
            new() { IconClass = "bi-archive", Title = "Retention Policies", Description = "Long-Term Mail Archive" },
            new() { IconClass = "bi-diagram-2", Title = "Cluster Failover", Description = "Service Continuity Ready" }
        ],
        Audiences =
        [
            new() { IconClass = "bi-building", Title = "Mid-Market & Corporate Offices", Description = "Consolidate hundreds of company mailboxes on predictable server capacity instead of per-seat fees." },
            new() { IconClass = "bi-shield-check", Title = "Regulated & Privacy-Focused Firms", Description = "Retain strict oversight of corporate mail storage, access policies and private retention." },
            new() { IconClass = "bi-diagram-3", Title = "Multi-Domain Group Companies", Description = "Administer subsidiary domains, shared role addresses and department mail flow together." },
            new() { IconClass = "bi-archive", Title = "Archive-Heavy Teams", Description = "Keep large attachments, engineering threads and multi-year mail inside TB-class storage." },
            new() { IconClass = "bi-send-plus", Title = "High-Output Business Teams", Description = "Maintain clean, warmed sending IPs for billing alerts, notifications and partner mail." },
            new() { IconClass = "bi-people", Title = "Internal IT Departments", Description = "Pair full server console control with optional engineering support when teams need backup." },
            new() { IconClass = "bi-shield-check", Title = "Always-On Businesses", Description = "Rely on redundancy and continuity measures for sales, support and time-critical approvals." },
            new() { IconClass = "bi-archive", Title = "Record-Dependent Organisations", Description = "Protect mailbox history with backup and recovery for contracts, approvals and customer threads." },
            new() { IconClass = "bi-lock", Title = "Compliance-Minded Teams", Description = "Protect confidential correspondence in transit with TLS-encrypted connections." }
        ],
        Packages =
        [
            new EmailPackagePlan
            {
                Slug = "starter-mail-server",
                Name = "Small Biz",
                Tagline = "Dedicated corporate mail server node with 1 TB NVMe RAID-1 storage for growing teams.",
                PriceDisplay = "₹12,000 / server / mo",
                UsdPriceDisplay = "$145 / server / mo",
                BillingPeriod = "Billed monthly / annually · Excl. 18% GST",
                MailboxQuantity = "Up to 250 mailboxes",
                StorageCapacity = "1 TB NVMe RAID-1",
                SupportedDomains = "Up to 10 corporate domains",
                SecuritySummary = "Anti-spam filtering + virus scan + 1 Dedicated IPv4",
                BackupSummary = "Daily automated local + off-site snapshots",
                SupportLevel = "Standard server onboarding & DNS setup",
                PlanInclusionBadge = "✓ 1 TB NVMe · 1 Dedicated IP · Private Node",
                Limitations = "Node specs: 4 vCPU, 8 GB RAM, 1 TB NVMe RAID-1, 1 dedicated IPv4 with verified reverse DNS (if provided).",
                IncludedFeatures =
                [
                    "Private corporate mail server dedicated to your domain",
                    "Browser webmail portal & administration console",
                    "1 TB enterprise NVMe RAID-1 redundant mail storage",
                    "1 dedicated IPv4 address with verified reverse DNS, if provided",
                    "Inbound anti-spam, malware protection & brute-force defense",
                    "SPF, DKIM & DMARC alignment configuration + 2048-bit RSA DKIM (where supported)"
                ]
            },
            new EmailPackagePlan
            {
                Slug = "business-mail-cluster",
                Name = "SME",
                Tagline = "High-performance corporate mail server with 2 TB NVMe RAID-10 storage and dual dedicated IPv4 addresses.",
                PriceDisplay = "₹24,000 / server / mo",
                UsdPriceDisplay = "$285 / server / mo",
                BillingPeriod = "Billed monthly / annually · Excl. 18% GST",
                MailboxQuantity = "Up to 1,500 mailboxes",
                StorageCapacity = "2 TB NVMe RAID-10",
                SupportedDomains = "Unlimited virtual domains & aliases",
                SecuritySummary = "Enhanced threat filtering, 2FA + 2 Dedicated IPv4s (if provided)",
                BackupSummary = "Automated daily encrypted off-site backups",
                SupportLevel = "Priority email server engineering & IP warm-up",
                PlanInclusionBadge = "✓ 2 TB NVMe · 2 Dedicated IPv4s · Admin Console",
                Limitations = "Node specs: 8 vCPU, 32 GB RAM, 2 TB NVMe RAID-10, 2 dedicated IPv4 addresses with verified reverse DNS (if provided).",
                IsHighlighted = true,
                HighlightBadge = "MOST POPULAR",
                IncludedFeatures =
                [
                    "Everything in Small Biz",
                    "Centralised multi-domain admin console & quota controls",
                    "Shared team calendars, contacts & distribution lists",
                    "2 TB enterprise NVMe RAID-10 + automated off-site backups",
                    "2 dedicated IPv4 addresses with verified reverse DNS, if provided",
                    "Priority business-hours engineering & onboarding support"
                ]
            },
            new EmailPackagePlan
            {
                Slug = "enterprise-mail-cluster",
                Name = "Corporate",
                Tagline = "High-availability corporate mail server cluster with 5 TB NVMe RAID-10 storage and 4 dedicated IPv4 addresses.",
                PriceDisplay = "₹45,000 / server / mo",
                UsdPriceDisplay = "$535 / server / mo",
                BillingPeriod = "Billed monthly / annually · Excl. 18% GST",
                MailboxQuantity = "Up to 5,000 mailboxes (within 5 TB & resource limits)",
                StorageCapacity = "5 TB NVMe RAID-10",
                SupportedDomains = "Unlimited domains & department groups",
                SecuritySummary = "Dedicated HA firewall, policy filtering & 4 Dedicated IPv4s",
                BackupSummary = "Real-time replication + 90-day archival snapshots",
                SupportLevel = "Dedicated senior mail engineer & priority SLA",
                PlanInclusionBadge = "✓ 5 TB NVMe · 4 Dedicated IPv4s · HA Cluster",
                Limitations = "Cluster specs: 16+ vCPU, 64 GB RAM, 5 TB NVMe RAID-10, 4 dedicated IPv4s with verified reverse DNS (if provided), archival retention & SLA.",
                IncludedFeatures =
                [
                    "Everything in SME",
                    "5 TB NVMe RAID-10 high-throughput enterprise storage",
                    "High-availability failover routing & outbound relay pool",
                    "4 dedicated IPv4 addresses with verified reverse DNS, if provided",
                    "Custom policy rules, quarantine & long-term audit retention",
                    "Dedicated senior mail server specialist coordination"
                ]
            }
        ],
        Faqs =
        [
            new FaqEntry { Id = "es-1", Category = "General Questions", Question = "What is a Dedicated Email Server from SuperEmailServers?", Answer = "A Dedicated Email Server is private corporate mail infrastructure provisioned exclusively for your organisation's domain, complete with dedicated NVMe storage, isolated sending IP addresses, webmail access and centralised administrative control." },
            new FaqEntry { Id = "es-2", Category = "General Questions", Question = "Why choose a dedicated email server over shared per-mailbox hosting?", Answer = "Shared hosting mixes sending reputation across tenants and restricts total storage per seat. A dedicated server gives your company terabyte-scale NVMe storage, predictable server-level pricing for large teams and dedicated IPs you control." },
            new FaqEntry { Id = "es-3", Category = "General Questions", Question = "Why should my business use custom domain email addresses?", Answer = "Communicating from addresses such as name@yourcompany.com strengthens brand credibility and allows complete SPF, DKIM and DMARC authentication across every corporate message." },

            new FaqEntry { Id = "es-4", Category = "Email Hosting", Question = "How many employee mailboxes can a single email server support?", Answer = "Capacity depends on fixed storage, CPU, memory, indexing and network resources: Small Biz supports up to 250 mailboxes on 1 TB NVMe, SME supports up to 1,500 mailboxes on 2 TB NVMe, and Corporate supports up to 5,000 mailboxes within its 5 TB NVMe and cluster resource limits." },
            new FaqEntry { Id = "es-5", Category = "Email Hosting", Question = "Can employees access corporate mail on desktop and mobile apps?", Answer = "Yes. Every server provides responsive browser webmail alongside encrypted IMAP, POP3 and SMTP connectivity so teams can use Outlook, Thunderbird, Apple Mail, iOS and Android mail apps smoothly." },
            new FaqEntry { Id = "es-6", Category = "Email Hosting", Question = "Can we manage multiple company domains on one server?", Answer = "Yes. Small Biz supports up to 10 corporate domains, while SME and Corporate support unlimited domains, shared role mailboxes and department aliases." },

            new FaqEntry { Id = "es-7", Category = "Email Server Features", Question = "What administration controls come with the email server?", Answer = "Administrators get a unified control console to create mailboxes, allocate per-user quotas inside the TB pool, configure aliases and auto-responders, enforce two-factor authentication and monitor mail delivery logs." },
            new FaqEntry { Id = "es-8", Category = "Email Server Features", Question = "How are spam, phishing and malicious attachments blocked?", Answer = "Each server includes multi-layer inbound filtering, real-time attachment malware scanning, brute-force login blocking, SSL/TLS encryption and strict DNS verification checks." },

            new FaqEntry { Id = "es-9", Category = "Pricing and Plans", Question = "Why are Email Server plans priced per server instead of per user?", Answer = "For growing organisations with hundreds of staff or large email archives, renting dedicated compute and terabyte NVMe capacity per server is far more economical than paying steep per-user license fees every month." },
            new FaqEntry { Id = "es-10", Category = "Pricing and Plans", Question = "Can we upgrade storage or cluster capacity later?", Answer = "Yes. You can scale smoothly from Small Biz (1 TB NVMe RAID-1) to SME (2 TB NVMe RAID-10) or Corporate (5 TB NVMe RAID-10), or add extra dedicated IPs and storage volumes anytime." },
            new FaqEntry { Id = "es-11", Category = "Pricing and Plans", Question = "Are servers billed monthly or yearly?", Answer = "Both Monthly and Yearly billing cycles are available in the pricing section above. Choosing Yearly includes 2 months free (17% savings) with locked-in annual pricing." },

            new FaqEntry { Id = "es-12", Category = "Security and Support", Question = "How do you configure deliverability and authentication on a new server?", Answer = "During onboarding our engineers set up dedicated IPv4 addresses with verified reverse DNS (if provided), SPF, DKIM and DMARC alignment configuration, and 2048-bit RSA DKIM signing (where supported). Note that a dedicated IP isolates IP reputation from other customers, while inbox placement still depends on sender behaviour and recipient-provider policies." },
            new FaqEntry { Id = "es-13", Category = "Security and Support", Question = "Can SuperEmailServers handle ongoing server management and monitoring?", Answer = "Yes. You can administer accounts with your internal IT team or add ongoing Email Management for patching, blacklist monitoring, backup checks and day-to-day mailbox administration." }
        ]
    };

    private static IReadOnlyList<EmailServiceOffering> BuildSixServiceOfferings() =>
    [
        new EmailServiceOffering
        {
            Slug = "hybrid-email",
            Name = "Hybrid Email",
            Tagline = "Split-domain routing with Google Workspace as your primary platform",
            ShortDescription = "Run Google Workspace for core teams while pairing Business Email, Titan, Enterprise Email, Microsoft 365, or Zoho Mail under one @company.com domain.",
            OverviewHeading = "Google Workspace as your main domain hub, paired seamlessly with secondary mailboxes.",
            OverviewBody = "Not every employee needs a full Google Workspace licence. Hybrid Email keeps Google Workspace as your primary email and collaboration platform for executives, finance and sales teams while routing frontline, warehouse, store or support staff to Business Email, Titan Business Email, Enterprise Email, Microsoft 365, or Zoho Mail—all under the exact same @yourcompany.com domain.",
            BestSuitedFor = "Growing companies running Google Workspace for core staff while pairing secondary mail tiers for frontline and branch teams.",
            RouteUrl = "/hybrid-email",
            IconClass = "bi-shuffle",
            LogoImagePath = "/images/logos/hybrid-email.svg",
            HeroImagePath = "/images/services/hybrid-email-hero.jpg",
            InclusionNote = "Hybrid Email deployments pair Google Workspace as the primary domain gateway with split-domain MX & transport routing to your chosen secondary email service, plus unified SPF/DKIM/DMARC alignment.",
            KeyFeatures =
            [
                "Google Workspace as your primary @yourcompany.com email & Drive platform",
                "Split-domain MX routing and SMTP dual-delivery rules to your second platform",
                "Pair Google Workspace with Business Email, Titan, Enterprise, M365 or Zoho Mail",
                "Unified SPF, multiple DKIM selectors & aligned DMARC policy across both hosts",
                "Zero bounce loops between Google Workspace users and secondary mailbox staff",
                "Centralised role aliases (info@, hr@, support@) across all departments",
                "Seamless upgrades anytime a secondary team member moves to Google Workspace",
                "Coordinated onboarding and DNS cutover without workflow interruption",
                "Unified global address list (shared address book)",
                "Free/busy and calendar sharing across environments",
                "Mailbox moves between on-premises and the cloud, in both directions",
                "Cloud archiving through Exchange Online Archiving"
            ],
            Benefits =
            [
                new() { IconClass = "bi-piggy-bank", Title = "Optimise Google Workspace Spend", Description = "Keep core staff on Google Workspace while routing other seats economically." },
                new() { IconClass = "bi-diagram-3", Title = "Unified Corporate Identity", Description = "Every employee communicates seamlessly from the same @yourcompany.com domain." },
                new() { IconClass = "bi-arrow-left-right", Title = "Precision Split-Domain Routing", Description = "Deliver internal mail between Workspace and paired hosts with zero bounces." },
                new() { IconClass = "bi-shield-check", Title = "Aligned SPF, DKIM & DMARC", Description = "Authenticate Google Workspace and secondary platforms cleanly in DNS." },
                new() { IconClass = "bi-arrow-up-right-circle", Title = "Instant Per-User Flexibility", Description = "Upgrade any secondary mailbox to Google Workspace anytime without friction." },
                new() { IconClass = "bi-headset", Title = "Single Team Supporting Both Hosts", Description = "One team coordinates Google Workspace routing, DNS and secondary mailboxes." },
                new() { IconClass = "bi-arrow-repeat", Title = "Flexible Mailbox Migration", Description = "Move mailboxes between on-premises Exchange and cloud tiers as you transition." },
                new() { IconClass = "bi-calendar2-week", Title = "Unified Address Book & Free/Busy", Description = "Share one company directory and calendar availability across both platforms." },
                new() { IconClass = "bi-sliders2", Title = "Centralised Mail-Flow Control", Description = "Control inbound and outbound routing across on-premises and cloud hosts." },
                new() { IconClass = "bi-search", Title = "Shared Tracking, MailTips & Search", Description = "Use message tracking, MailTips and multi-mailbox search across environments." },
                new() { IconClass = "bi-cloud-arrow-up", Title = "Cloud Archiving Option", Description = "Add Exchange Online Archiving for selected users without moving every seat." },
                new() { IconClass = "bi-window", Title = "Single Outlook on the Web URL", Description = "Give users one webmail address whether boxes sit on-site or in the cloud." }
            ],
            SecurityHighlights =
            [
                new() { IconClass = "bi-shield-exclamation", Title = "Split-Domain Threat Protection", Description = "Inbound anti-spam and malware checks screen mail entering Google Workspace and your paired host." },
                new() { IconClass = "bi-patch-check", Title = "Unified SPF & Dual DKIM Alignment", Description = "Authorise both mail platforms under one domain policy so external servers trust every message." },
                new() { IconClass = "bi-person-lock", Title = "Centralised User & Access Controls", Description = "Manage password policies, 2FA rules and department permissions cleanly across all staff tiers." }
            ],
            TechSpecs =
            [
                new() { IconClass = "bi-lock", Title = "TLS Hybrid Routing", Description = "Certificate-Secured Flow" },
                new() { IconClass = "bi-arrow-left-right", Title = "Zero-Bounce Sync", Description = "Dual-Host Mail Delivery" },
                new() { IconClass = "bi-sliders", Title = "Mail-Flow Rules", Description = "Custom Routing Control" },
                new() { IconClass = "bi-calendar2-week", Title = "Shared Directory", Description = "Unified Address & Free/Busy" },
                new() { IconClass = "bi-search", Title = "Cross-Host Search", Description = "MailTips & Tracking" },
                new() { IconClass = "bi-archive", Title = "Cloud Archiving", Description = "Selective Retention Option" }
            ],
            Audiences =
            [
                new() { IconClass = "bi-shop-window", Title = "Retail & Multi-Branch Chains", Description = "Run HQ teams on Google Workspace while branch managers use your paired second service." },
                new() { IconClass = "bi-gear", Title = "Manufacturing & Logistics", Description = "Keep management on Google Workspace while plant and QA teams share @company.com." },
                new() { IconClass = "bi-mortarboard", Title = "Schools & Institutes", Description = "Keep faculty on Google Workspace while lab or student groups use economical mail tiers." },
                new() { IconClass = "bi-headset", Title = "Support & Field Operations", Description = "Provision shared role queues and mobile mailboxes alongside your main Workspace tenant." },
                new() { IconClass = "bi-graph-up-arrow", Title = "Cost-Conscious Scale-Ups", Description = "Control Google Workspace licensing spend as headcount expands from 30 to 500+ staff." },
                new() { IconClass = "bi-building-check", Title = "Phased Cloud Transitions", Description = "Adopt Google Workspace department by department while keeping existing mailboxes active." },
                new() { IconClass = "bi-people", Title = "Mixed-Environment Teams", Description = "Staff on different platforms share one address list and see each other's availability." },
                new() { IconClass = "bi-building", Title = "Multi-Site Businesses", Description = "Keep some mailboxes on local infrastructure and others in the cloud under one email domain." },
                new() { IconClass = "bi-sliders", Title = "IT Admins Needing Central Control", Description = "Manage mailboxes and mail flow from one administration centre." }
            ],
            Packages =
            [
                new EmailPackagePlan
                {
                    Slug = "hybrid-standard-tier",
                    Name = "Small Biz",
                    Tagline = "Google Workspace for core staff paired with Business Email or Zoho Mail Lite mailboxes.",
                    PriceDisplay = "₹50 / mailbox / mo",
                    UsdPriceDisplay = "$0.53 / mailbox / mo",
                    BillingPeriod = "Scoped split-domain configuration",
                    MailboxQuantity = "Core Workspace seats + flexible secondary seats",
                    StorageCapacity = "30 GB–5 TB on Workspace; 5–10 GB secondary",
                    SupportedDomains = "Single @yourcompany.com domain across both hosts",
                    SecuritySummary = "Unified SPF, dual DKIM selectors & aligned DMARC",
                    BackupSummary = "Google Workspace Vault + secondary mailbox sync",
                    SupportLevel = "Split-domain routing setup & business-hours support",
                    PlanInclusionBadge = "✓ Split-Domain Routed Setup",
                    Limitations = "Google Workspace acts as your primary domain gateway while designated users route cleanly to Business Email or Zoho Mail.",
                    IncludedFeatures =
                    [
                        "Full @yourcompany.com domain identity",
                        "Browser webmail + IMAP/POP/SMTP access",
                        "Zero-bounce routing with Google Workspace users",
                        "Individual DKIM signing on secondary host",
                        "Combined SPF + DMARC alignment setup",
                        "Seamless upgrade path onto Google Workspace"
                    ]
                },
                new EmailPackagePlan
                {
                    Slug = "hybrid-business-tier",
                    Name = "SME",
                    Tagline = "Google Workspace collaboration hub paired with Titan Business Email or Enterprise Email.",
                    PriceDisplay = "₹150 / mailbox / mo",
                    UsdPriceDisplay = "$1.59 / mailbox / mo",
                    BillingPeriod = "Scoped split-domain configuration",
                    MailboxQuantity = "Multi-department Workspace & secondary pools",
                    StorageCapacity = "2 TB+ on Workspace; 5 GB–50 GB secondary",
                    SupportedDomains = "Primary domain + department & role aliases",
                    SecuritySummary = "2FA, dual-host DMARC alignment & shared aliases",
                    BackupSummary = "Retention & mailbox sync across both platforms",
                    SupportLevel = "Priority split-domain engineering & onboarding",
                    PlanInclusionBadge = "✓ Dual-Host Routing & Aliases",
                    Limitations = "Pairs Google Workspace for collaboration teams with Titan Business Email or Enterprise Email for departments.",
                    IsHighlighted = true,
                    HighlightBadge = "MOST POPULAR",
                    IncludedFeatures =
                    [
                        "Everything in Small Biz",
                        "High-capacity secondary mailboxes (5 GB–50 GB)",
                        "Shared group addresses & catch-all routing",
                        "Calendar, contacts & mobile app access",
                        "End-to-end transport rule verification",
                        "Priority routing & DNS troubleshooting"
                    ]
                },
                new EmailPackagePlan
                {
                    Slug = "hybrid-enterprise-mesh",
                    Name = "Corporate",
                    Tagline = "Co-existence routing between Google Workspace and Microsoft 365 on one shared corporate domain.",
                    PriceDisplay = "₹250 / mailbox / mo",
                    UsdPriceDisplay = "$2.64 / mailbox / mo",
                    BillingPeriod = "Scoped enterprise co-existence",
                    MailboxQuantity = "Enterprise & multi-branch cross-suite rollouts",
                    StorageCapacity = "Workspace Drive + M365 Exchange/Teams per role",
                    SupportedDomains = "Multiple corporate domains, groups & routing",
                    SecuritySummary = "Dual-suite SPF/DKIM/DMARC, S/MIME & policy routing",
                    BackupSummary = "Archival & compliance retention options",
                    SupportLevel = "Dedicated onboarding architect & ongoing care",
                    PlanInclusionBadge = "✓ Cross-Suite Enterprise Mesh",
                    Limitations = "Enables departments using Google Workspace and Microsoft 365 to share one corporate domain seamlessly.",
                    IncludedFeatures =
                    [
                        "Co-existence across Google Workspace & Microsoft 365",
                        "Unified internal mail delivery without bounce loops",
                        "Multi-domain split routing & relay policies",
                        "Archival retention & compliance alignment",
                        "Cross-platform role transitions & coordination",
                        "Dedicated hybrid infrastructure specialist"
                    ]
                }
            ],
            Faqs = HybridFaqs()
        },
        new EmailServiceOffering
        {
            Slug = "business-email",
            Name = "Business Email",
            Tagline = "Simple and powerful webmail",
            ShortDescription = "Lightweight domain-based mailboxes built for everyday client correspondence without extra office-suite costs.",
            OverviewHeading = "Simple, dependable email for everyday business.",
            OverviewBody = "Business Email gives growing teams clean, custom-domain email addresses without forcing an expensive office suite purchase. Send, receive and organise company correspondence from any browser, desktop client or smartphone with straightforward mailbox control.",
            BestSuitedFor = "Small businesses, freelancers, local companies and teams needing essential domain email.",
            RouteUrl = "/business-email",
            IconClass = "bi-envelope-check",
            LogoImagePath = "/images/logos/business-email.svg",
            HeroImagePath = "/images/services/business-email-hero.jpg",
            InclusionNote = "Business Email plans focus purely on reliable custom-domain mailboxes, webmail, IMAP/POP/SMTP connectivity, aliases and spam/virus filtering.",
            KeyFeatures =
            [
                "Custom email addresses matching your own company domain",
                "Responsive browser-based webmail portal accessible anywhere",
                "IMAP, POP3 and SMTP connectivity for Outlook, Apple Mail and mobile apps",
                "Integrated personal calendar, address book and task tools where supported",
                "Automated spam filtering and virus scanning on incoming and outgoing mail",
                "Email aliases, forwarding rules and out-of-office auto-responders",
                "Centralised admin panel to create, resize or reset employee mailboxes",
                "Guided MX, SPF, DKIM and DMARC DNS setup assistance",
                "IMAP import or migration tool for existing mailboxes",
                "Catch-all mailbox and auto-reply options",
                "AI email writing assistant (plan-dependent)",
                "Activity logs and security centre"
            ],
            Benefits =
            [
                new() { IconClass = "bi-patch-check", Title = "Consistent Brand Identity", Description = "Build trust on every email with addresses matching your company domain." },
                new() { IconClass = "bi-wallet2", Title = "Cost-Focused Mailbox Licensing", Description = "Pay strictly for business mailboxes without unnecessary office-suite fees." },
                new() { IconClass = "bi-laptop", Title = "Work From Browser or Mail App", Description = "Access webmail cleanly or connect Outlook, Thunderbird and mobile apps." },
                new() { IconClass = "bi-shield-check", Title = "Built-In Threat Filtering", Description = "Protect daily inboxes with managed anti-spam and attachment virus checks." },
                new() { IconClass = "bi-people", Title = "Simple Team Scaling", Description = "Add employee mailboxes, role aliases and forwarders from one dashboard." },
                new() { IconClass = "bi-sliders", Title = "Clean DNS & Mailbox Setup", Description = "Get clear MX, SPF and DKIM setup instructions tailored to your domain." },
                new() { IconClass = "bi-box-arrow-in-right", Title = "Guided Mailbox Migration", Description = "Import existing mail smoothly via built-in IMAP migration tools." },
                new() { IconClass = "bi-stars", Title = "AI Email Writing Assistant", Description = "Describe the email you need and draft replies with AI where supported." },
                new() { IconClass = "bi-patch-check-fill", Title = "Sender Authentication & Anti-Spoofing", Description = "Verify domain mail with SPF, DKIM and DMARC to catch spoofed messages." },
                new() { IconClass = "bi-key", Title = "Password-Protected Emails", Description = "Lock sensitive messages with a password so only intended readers open it." },
                new() { IconClass = "bi-translate", Title = "Multi-Language Interface & Signatures", Description = "Switch mailbox languages and customise signatures and profile display." },
                new() { IconClass = "bi-inbox", Title = "Catch-All & Auto-Reply Controls", Description = "Capture misaddressed mail and configure auto-replies and forwarding rules." }
            ],
            SecurityHighlights =
            [
                new() { IconClass = "bi-shield-exclamation", Title = "Automated Spam & Virus Screening", Description = "Provider filtering screens incoming and outgoing business messages for spam waves and malware." },
                new() { IconClass = "bi-patch-check", Title = "SPF, DKIM & DMARC Setup", Description = "Clean DNS authentication records help receiving servers validate your brand domain." },
                new() { IconClass = "bi-laptop", Title = "Webmail & Client Security", Description = "Browser portal, Outlook and mobile mail apps connect cleanly via encrypted protocols." }
            ],
            TechSpecs =
            [
                new() { IconClass = "bi-person-lock", Title = "2FA Account Login", Description = "Plan-Based Multi-Factor Auth" },
                new() { IconClass = "bi-lock", Title = "Encrypted Storage", Description = "Protected Mailbox Data" },
                new() { IconClass = "bi-journal-check", Title = "Activity & Audit Logs", Description = "Central Login Security Hub" },
                new() { IconClass = "bi-eye-slash", Title = "Tracking-Link Filter", Description = "Privacy Link Stripping" },
                new() { IconClass = "bi-key", Title = "Password-Locked Mail", Description = "Protected Sensitive Emails" },
                new() { IconClass = "bi-server", Title = "Isolated Mail Tier", Description = "Separate From Web Hosting" }
            ],
            Audiences =
            [
                new() { IconClass = "bi-rocket-takeoff", Title = "New Businesses & Startups", Description = "Move beyond free personal webmail addresses with a credible domain email presence." },
                new() { IconClass = "bi-shop", Title = "Retail & Local Companies", Description = "Set up clean sales@, billing@ and info@ addresses for customer inquiries." },
                new() { IconClass = "bi-person-workspace", Title = "Consultants & Freelancers", Description = "Keep client communication separated in a dedicated, distraction-free business inbox." },
                new() { IconClass = "bi-diagram-2", Title = "Small Service Teams", Description = "Coordinate shared department addresses and aliases without complex IT administration." },
                new() { IconClass = "bi-briefcase", Title = "Field & Hybrid Staff", Description = "Give mobile teams consistent access to company mail from phones and laptops." },
                new() { IconClass = "bi-server", Title = "Dedicated Mail Seekers", Description = "Keep email separate from website hosting for cleaner mailbox administration." },
                new() { IconClass = "bi-building", Title = "Small Businesses", Description = "Run professional domain email without a full office suite." },
                new() { IconClass = "bi-envelope-at", Title = "Teams Using Outlook or Thunderbird", Description = "Connect existing desktop and phone mail apps over standard protocols." },
                new() { IconClass = "bi-arrow-left-right", Title = "Teams Migrating From Another Host", Description = "Import existing mailboxes over IMAP and keep working during the move." }
            ],
            Packages =
            [
                new EmailPackagePlan
                {
                    Slug = "be-starter",
                    Name = "Small Biz",
                    Tagline = "Entry domain email for solo professionals and small teams (5 GB base).",
                    PriceDisplay = "₹50 / mailbox / mo",
                    UsdPriceDisplay = "$0.53 / mailbox / mo",
                    BillingPeriod = "Billed monthly / annually · Excl. 18% GST",
                    MailboxQuantity = "Per mailbox (start with 1+ accounts)",
                    StorageCapacity = "5 GB per mailbox",
                    SupportedDomains = "1 domain",
                    SecuritySummary = "Standard anti-spam & anti-virus filtering",
                    BackupSummary = "Not included by default (confirm add-on)",
                    SupportLevel = "Setup & DNS configuration guidance",
                    PlanInclusionBadge = "✓ Webmail + IMAP/POP Access",
                    Limitations = "Standalone email service (shop.celexsa.com base: ₹50 / $0.53 per 5 GB); does not include office document suites.",
                    IncludedFeatures =
                    [
                        "Custom domain email address",
                        "5 GB mailbox quota included",
                        "Webmail + IMAP / POP / SMTP access",
                        "Email aliases & forwarding where supported",
                        "Domain DNS configuration guidance"
                    ]
                },
                new EmailPackagePlan
                {
                    Slug = "be-growth",
                    Name = "SME",
                    Tagline = "Doubled 10 GB mailbox storage (5 GB base + 5 GB storage pack) for active teams.",
                    PriceDisplay = "₹100 / mailbox / mo",
                    UsdPriceDisplay = "$1.06 / mailbox / mo",
                    BillingPeriod = "Billed monthly / annually · Excl. 18% GST",
                    MailboxQuantity = "Multi-user mailbox allocation",
                    StorageCapacity = "10 GB per mailbox",
                    SupportedDomains = "Primary domain + aliases",
                    SecuritySummary = "Spam filtering + SPF/DKIM/DMARC DNS guidance",
                    BackupSummary = "Optional backup scope on request",
                    SupportLevel = "Priority ticket & onboarding support",
                    PlanInclusionBadge = "✓ 10 GB Quota & Shared Aliases",
                    Limitations = "Includes ₹50 ($0.53) additional 5 GB storage block per mailbox over base quota.",
                    IsHighlighted = true,
                    HighlightBadge = "RECOMMENDED",
                    IncludedFeatures =
                    [
                        "Everything in Small Biz",
                        "Expanded 10 GB mailbox storage",
                        "Department aliases (sales@, support@)",
                        "Desktop & mobile mail client guidance",
                        "Priority onboarding assistance"
                    ]
                },
                new EmailPackagePlan
                {
                    Slug = "be-pro",
                    Name = "Corporate",
                    Tagline = "Expanded 15 GB standalone business email (5 GB + two 5 GB packs) for busy teams.",
                    PriceDisplay = "₹150 / mailbox / mo",
                    UsdPriceDisplay = "$1.59 / mailbox / mo",
                    BillingPeriod = "Billed monthly / annually · Excl. 18% GST",
                    MailboxQuantity = "Team-wide mailboxes",
                    StorageCapacity = "15 GB per mailbox",
                    SupportedDomains = "Domain & alias support",
                    SecuritySummary = "Provider anti-spam, malware & account controls",
                    BackupSummary = "Confirmed per package",
                    SupportLevel = "Assisted setup & ongoing support",
                    PlanInclusionBadge = "✓ 15 GB High-Capacity Mailbox",
                    Limitations = "No built-in office document editing suite; upgrade to Enterprise Email / Workspace / M365 for 30 GB+.",
                    IncludedFeatures =
                    [
                        "Everything in SME",
                        "15 GB per-mailbox storage quota",
                        "Centralised password & mailbox control",
                        "Multi-device sync guidance",
                        "Ongoing configuration support"
                    ]
                }
            ],
            Faqs =
            [
                new FaqEntry { Id = "be-1", Category = "General", Question = "Who is Business Email best suited for?", Answer = "Business Email is ideal for small businesses, freelancers and teams that want reliable custom-domain mailboxes without paying for full document-collaboration suites." },
                new FaqEntry { Id = "be-2", Category = "General", Question = "Do I need my own domain name to use Business Email?", Answer = "Yes, business email addresses operate on a domain you own or control, such as yourcompany.com. Our team assists with updating MX and authentication records." },
                new FaqEntry { Id = "be-3", Category = "Features & Access", Question = "Can I use Business Email with Outlook or Apple Mail?", Answer = "Yes, Business Email supports standard IMAP, POP and SMTP access for compatible desktop and mobile mail clients in addition to browser webmail." },
                new FaqEntry { Id = "be-4", Category = "Features & Access", Question = "Can I create department aliases like sales@ or info@?", Answer = "Yes, email aliases and forwarding addresses can be configured in the admin console where supported by the chosen package." },
                new FaqEntry { Id = "be-5", Category = "Plans & Billing", Question = "Can I add more mailboxes or upgrade storage later?", Answer = "Yes, additional mailboxes or higher-capacity plans can be added as your staff count or storage needs expand." },
                new FaqEntry { Id = "be-6", Category = "Plans & Billing", Question = "How are Business Email plans billed?", Answer = "Benchmark pricing reflects annual commitments per mailbox (excl. 18% GST), with INR and USD views available from the top bar." }
            ]
        },

        new EmailServiceOffering
        {
            Slug = "titan-business-email",
            Name = "Titan Business Email",
            Tagline = "Modern business email built for client-facing teams",
            ShortDescription = "Dedicated business email platform combining clean webmail, native mobile apps, read receipts, templates and follow-up tools.",
            OverviewHeading = "Business email with tools that help your team stay productive.",
            OverviewBody = "Titan Business Email upgrades standard custom-domain mail into a responsive communication workspace. Built specifically for growing businesses, it pairs fast webmail and dedicated iOS/Android apps with practical sales and productivity features like scheduled send, email templates and follow-up reminders.",
            BestSuitedFor = "Small and medium-sized businesses, sales teams and client-facing professionals wanting modern email productivity tools.",
            RouteUrl = "/titan-business-email",
            IconClass = "bi-send-check",
            LogoImagePath = "/images/logos/titan-business-email.svg",
            HeroImagePath = "/images/services/titan-business-email-hero.jpg",
            AnnualBillingMonths = 12,
            InclusionNote = "Titan Business Email packages include Titan Rich Webmail, native iOS & Android apps, integrated calendar/contacts, custom DKIM, and productivity tools scaled by edition.",
            KeyFeatures =
            [
                "Custom-domain email addresses with fast, uncluttered webmail",
                "Dedicated Titan mobile apps for iOS and Android alongside IMAP/POP",
                "Integrated calendar and shared contact management",
                "Email templates and one-click canned responses for faster replies",
                "Read receipts and follow-up reminders to track important conversations",
                "Scheduled send and undo-send controls for outbound precision",
                "Anti-spam, anti-phishing and two-factor authentication (edition-dependent)",
                "Multi-account webmail switching and domain DNS guidance",
                "Catch-all mailbox and IMAP import",
                "Domain verification during setup",
                "Desktop apps alongside Android and iOS apps",
                "Shareable calendars with day, week and month views"
            ],
            Benefits =
            [
                new() { IconClass = "bi-lightning-charge", Title = "Faster Client Follow-Ups", Description = "Keep client threads moving with templates, send later and reminders." },
                new() { IconClass = "bi-phone", Title = "Purpose-Built Mobile Apps", Description = "Manage mail, calendar and alerts on dedicated Titan iOS and Android apps." },
                new() { IconClass = "bi-eye", Title = "Visibility With Read Receipts", Description = "Know right away when key client proposals are opened on supported plans." },
                new() { IconClass = "bi-shield-check", Title = "Phishing & Account Protection", Description = "Guard company mail with anti-spam filtering, malware checks and 2FA." },
                new() { IconClass = "bi-calendar2-week", Title = "Integrated Calendar & Contacts", Description = "Schedule meetings and share team contacts alongside your inbox." },
                new() { IconClass = "bi-inbox", Title = "Priority Inbox Sorting", Description = "Keep key client conversations focused above automated notifications." },
                new() { IconClass = "bi-stars", Title = "AI Inbox Labels & AI Writing", Description = "Triage replies with AI labels and polish drafts where plan supports it." },
                new() { IconClass = "bi-robot", Title = "In-Inbox AI Assistant", Description = "Summarise threads, locate invoices and book meetings from your inbox." },
                new() { IconClass = "bi-patch-check", Title = "Automatic Email Authentication", Description = "Configure SPF, DKIM and DMARC automatically to protect domain trust." },
                new() { IconClass = "bi-calendar2-event", Title = "Cross-Provider Calendar Invites", Description = "Send invites compatible with Gmail, Outlook and Apple Mail calendars." },
                new() { IconClass = "bi-inbox-fill", Title = "Catch-All Mailbox & IMAP Import", Description = "Capture misaddressed mail and import existing accounts over IMAP." },
                new() { IconClass = "bi-funnel", Title = "Smart Filters & Threaded Conversations", Description = "Group related messages into threads and automate inbox sorting rules." }
            ],
            SecurityHighlights =
            [
                new() { IconClass = "bi-shield-exclamation", Title = "Anti-Phishing & Malware Defense", Description = "Advanced threat screening blocks suspicious senders, spoofing attempts and malicious attachments." },
                new() { IconClass = "bi-patch-check", Title = "Automatic Domain Authentication", Description = "Automated SPF, DKIM and DMARC setup keeps outbound client correspondence verified." },
                new() { IconClass = "bi-phone", Title = "App & Multi-Account Access Control", Description = "Switch securely between accounts across rich webmail and dedicated Titan mobile apps." }
            ],
            TechSpecs =
            [
                new() { IconClass = "bi-person-lock", Title = "Two-Factor Auth (2FA)", Description = "Verified Account Sign-In" },
                new() { IconClass = "bi-cloud-check", Title = "Daily Email Backups", Description = "Loss-Prevention Protection" },
                new() { IconClass = "bi-arrow-counterclockwise", Title = "Pull-Back Delivery", Description = "Retrieve Sent Emails" },
                new() { IconClass = "bi-lock", Title = "Encrypted Business Mail", Description = "Custom DKIM & Data Safety" },
                new() { IconClass = "bi-funnel", Title = "Priority Threat Sort", Description = "Focused Safe Inbox Triage" },
                new() { IconClass = "bi-box-arrow-in-right", Title = "One-Click Import", Description = "Encrypted IMAP Migration" }
            ],
            Audiences =
            [
                new() { IconClass = "bi-graph-up", Title = "Sales & Business Development", Description = "Track outbound outreach using read receipts, templates and reminder nudges." },
                new() { IconClass = "bi-briefcase", Title = "Agencies & Studios", Description = "Keep client communication polished with fast webmail and multi-account support." },
                new() { IconClass = "bi-building", Title = "Growing SMBs", Description = "Adopt a modern email experience without full office-suite licensing overhead." },
                new() { IconClass = "bi-people", Title = "Customer Support Teams", Description = "Reply consistently using reusable message templates and shared aliases." },
                new() { IconClass = "bi-person-badge", Title = "Founders & Executives", Description = "Stay organised with Priority Inbox and mobile-first calendar scheduling." },
                new() { IconClass = "bi-laptop", Title = "Mobile-First Teams", Description = "Collaborate smoothly on the go using Titan's dedicated iOS and Android apps." },
                new() { IconClass = "bi-person-check", Title = "Business Professionals", Description = "Triage a busy inbox with AI labels and a reply-needed view." },
                new() { IconClass = "bi-building", Title = "Small Businesses", Description = "Draft client emails faster with AI writing and reusable templates." },
                new() { IconClass = "bi-receipt", Title = "Admin & Finance Inboxes", Description = "Find invoices and summarise long threads with the in-inbox assistant." }
            ],
            Packages =
            [
                new EmailPackagePlan
                {
                    Slug = "titan-pro",
                    Name = "Small Biz",
                    Tagline = "For bloggers and growing teams — 5 GB storage per email account.",
                    PriceDisplay = "₹75 / acc / mo",
                    UsdPriceDisplay = "$0.80 / acc / mo",
                    BillingPeriod = "Renews at ₹75/acc/mo · Billed ₹900/year · Excl. 18% GST",
                    MailboxQuantity = "Per email account",
                    StorageCapacity = "5 GB per email account",
                    SupportedDomains = "Custom domain + 1 alias/mbx",
                    SecuritySummary = "Advanced Anti-virus, Anti-spam, 2FA, Data Encryption & Custom DKIM",
                    BackupSummary = "One-click import of existing emails & contacts",
                    SupportLevel = "24/7 Titan setup, DNS & onboarding support",
                    PlanInclusionBadge = "✓ ₹75/mo · Renews at ₹75/acc/mo",
                    Limitations = "Includes 1 external forwarder, 1 email alias/mbx, 10 read receipts, 1 email template & 1 contact group.",
                    IncludedFeatures =
                    [
                        "5 GB email storage per email account",
                        "Rich Webmail & native apps for iOS and Android",
                        "Inbuilt Calendar, Contacts & Multi-account support",
                        "10 Read Receipts, 1 Email Template & 1 Contact Group",
                        "Send Later, Priority Inbox, Follow-up Reminders & Undo Send",
                        "Advanced Anti-virus, Anti-spam, 2FA & Custom DKIM support",
                        "IMAP/POP3, HTML Signatures, Auto-reply, 1 Alias/mbx & Catchall"
                    ]
                },
                new EmailPackagePlan
                {
                    Slug = "titan-business",
                    Name = "SME",
                    Tagline = "For solopreneurs and active teams — 10 GB storage per email account.",
                    PriceDisplay = "₹125 / acc / mo",
                    UsdPriceDisplay = "$1.32 / acc / mo",
                    BillingPeriod = "Renews at ₹125/acc/mo · Billed ₹1,500/year · Excl. 18% GST",
                    MailboxQuantity = "Per email account",
                    StorageCapacity = "10 GB per email account",
                    SupportedDomains = "Custom domain + 10 aliases/mbx",
                    SecuritySummary = "Advanced Anti-virus, Anti-spam, 2FA, Data Encryption & Custom DKIM",
                    BackupSummary = "One-click import & Email Transfer Rules",
                    SupportLevel = "24/7 Titan onboarding & DNS guidance",
                    PlanInclusionBadge = "✓ ₹125/mo · Renews at ₹125/acc/mo",
                    Limitations = "Includes 3 external forwarders, 10 email aliases/mbx, Unlimited Read Receipts, Templates & Contact Groups.",
                    IsHighlighted = true,
                    HighlightBadge = "POPULAR",
                    IncludedFeatures =
                    [
                        "10 GB email storage per email account",
                        "Rich Webmail & native apps for iOS and Android",
                        "Unlimited Read Receipts, Email Templates & Contact Groups",
                        "Send Later, Priority Inbox, Grammar Check & Follow-up Reminders",
                        "HTML in Composer, Send as Alias, Turbo Search & Undo Send",
                        "Two-Factor Authentication (2FA), Data Encryption & Custom DKIM",
                        "IMAP/POP3, 10 Aliases/mbx, Catchall & 3 External Forwarders"
                    ]
                },
                new EmailPackagePlan
                {
                    Slug = "titan-premium",
                    Name = "Corporate",
                    Tagline = "For growing businesses — 50 GB storage per email account with full tools.",
                    PriceDisplay = "₹250 / acc / mo",
                    UsdPriceDisplay = "$2.64 / acc / mo",
                    BillingPeriod = "Renews at ₹250/acc/mo · Billed ₹3,000/year · Excl. 18% GST",
                    MailboxQuantity = "Per email account",
                    StorageCapacity = "50 GB per email account",
                    SupportedDomains = "Custom domain + 10 aliases/mbx",
                    SecuritySummary = "Two-Factor Authentication (2FA), Data Encryption & Custom DKIM",
                    BackupSummary = "One-click import & Email Transfer Rules",
                    SupportLevel = "24/7 dedicated onboarding support",
                    PlanInclusionBadge = "✓ ₹250/mo · Renews at ₹250/acc/mo",
                    Limitations = "Includes 3 external forwarders, 10 email aliases/mbx, Unlimited Read Receipts, Templates & Contact Groups.",
                    IncludedFeatures =
                    [
                        "50 GB email storage per email account",
                        "Rich Webmail & native apps for iOS and Android",
                        "Unlimited Read Receipts, Email Templates & HTML Signatures",
                        "Unlimited Contact Groups, Priority Inbox & Follow-up Reminders",
                        "Send Later, Turbo Search, HTML in Composer & Email Transfer Rules",
                        "Two-Factor Authentication (2FA), Data Encryption & Custom DKIM",
                        "IMAP/POP3, 10 Aliases/mbx, Catchall & 3 External Forwarders"
                    ]
                }
            ],
            Faqs =
            [
                new FaqEntry { Id = "ti-1", Category = "General", Question = "How is Titan Business Email licensed?", Answer = "Titan Business Email is distributed through authorized hosting partners, meaning package storage tiers (10 GB to 50 GB) and renewal terms depend on the selected plan." },
                new FaqEntry { Id = "ti-2", Category = "General", Question = "What makes Titan different from basic webmail?", Answer = "Titan includes a modern browser interface, dedicated mobile apps, read receipts, reusable email templates, scheduled send and follow-up reminders." },
                new FaqEntry { Id = "ti-3", Category = "Features & Access", Question = "Does Titan include mobile apps and desktop mail client support?", Answer = "Yes, Titan offers dedicated iOS and Android apps plus standard IMAP/POP settings for Outlook and Apple Mail." },
                new FaqEntry { Id = "ti-4", Category = "Features & Access", Question = "Is two-factor authentication (2FA) supported on Titan?", Answer = "Yes, 2FA and enhanced inbox productivity features are available on eligible Small Biz, SME and Corporate editions." },
                new FaqEntry { Id = "ti-5", Category = "Plans & Billing", Question = "Can we upgrade from Small Biz to SME or Corporate later?", Answer = "Yes, accounts can typically be upgraded to unlock higher storage and unlimited productivity features." },
                new FaqEntry { Id = "ti-6", Category = "Plans & Billing", Question = "Are Titan renewal terms disclosed upfront?", Answer = "Yes, annual rates and applicable renewal conditions are confirmed clearly prior to billing." }
            ]
        },

        new EmailServiceOffering
        {
            Slug = "enterprise-email",
            Name = "Enterprise Email",
            Tagline = "Corporate-class email built for structured teams",
            ShortDescription = "High-capacity corporate email hosting with centralised domain administration, shared calendars, retention options and strong filtering.",
            OverviewHeading = "Corporate email built for organized teams.",
            OverviewBody = "Enterprise Email is built for established organisations that need higher mailbox quotas, structured administrative oversight and dependable team collaboration across departments. Manage multiple domains, distribution lists, shared calendars and policy controls clearly from a unified console.",
            BestSuitedFor = "Established businesses, multi-department organizations and teams with structured email administration needs.",
            RouteUrl = "/enterprise-email",
            IconClass = "bi-building-check",
            LogoImagePath = "/images/logos/enterprise-email.svg",
            HeroImagePath = "/images/services/enterprise-email-hero.jpg",
            InclusionNote = "Enterprise Email includes high-capacity per-mailbox quotas, multi-domain administration, shared calendars, distribution lists and optional retention scopes.",
            KeyFeatures =
            [
                "Generous 30 GB to 50 GB+ per-mailbox storage allocations",
                "Centralised administration across users, departments and domains",
                "Delegated and role-based admin controls for IT teams",
                "Enhanced anti-spam, malware and impersonation filtering",
                "Shared calendars, company address books and distribution lists",
                "Email retention, archiving and backup options (tier-dependent)",
                "Policy enforcement and activity reporting where supported",
                "Priority onboarding and multi-domain DNS guidance",
                "Shared and role mailboxes such as sales@ and support@",
                "Group email accounts with moderators and members",
                "Email policies and audit logs",
                "S/MIME encryption option (plan-dependent)"
            ],
            Benefits =
            [
                new() { IconClass = "bi-hdd-network", Title = "High Per-Mailbox Capacity", Description = "Handle large attachments and multi-year history with 30 GB–50 GB+ quotas." },
                new() { IconClass = "bi-diagram-3", Title = "Centralised IT Governance", Description = "Manage user provisioning, password rules and multi-domain aliases centrally." },
                new() { IconClass = "bi-calendar-check", Title = "Departmental Collaboration", Description = "Share calendars, task lists, contacts and group lists across departments." },
                new() { IconClass = "bi-shield-exclamation", Title = "Stronger Threat Screening", Description = "Stop spam, spoofing attempts and dangerous payloads before inbox delivery." },
                new() { IconClass = "bi-archive", Title = "Retention & Archiving Options", Description = "Set mailbox retention and backup facilities matching corporate policies." },
                new() { IconClass = "bi-headset", Title = "Priority Corporate Onboarding", Description = "Structure domains, distribution lists and access controls cleanly with us." },
                new() { IconClass = "bi-journal-text", Title = "Audit Logs & Email Policies", Description = "Apply company email policies and track user activity via audit logs." },
                new() { IconClass = "bi-lock", Title = "S/MIME Message Encryption", Description = "Sign and encrypt confidential emails using S/MIME on supported plans." },
                new() { IconClass = "bi-shield-lock", Title = "Data Loss Prevention Controls", Description = "Limit accidental sharing of sensitive data using DLP on supported tiers." },
                new() { IconClass = "bi-people-fill", Title = "Shared Team Mailboxes", Description = "Answer sales@ and support@ mailboxes cleanly across assigned staff." },
                new() { IconClass = "bi-phone", Title = "Mobile Access Management", Description = "Control which phones and tablets can reach company mail on higher plans." },
                new() { IconClass = "bi-person-badge", Title = "Directory & Single Sign-On", Description = "Manage identities in one directory with SSO across connected tools." }
            ],
            SecurityHighlights =
            [
                new() { IconClass = "bi-funnel", Title = "Impersonation & Threat Screening", Description = "Enhanced inbound filtering stops phishing, spoofing and hazardous payloads before inbox delivery." },
                new() { IconClass = "bi-patch-check", Title = "Multi-Domain DNS Authentication", Description = "Unified SPF, DKIM and DMARC policies safeguard every subsidiary and brand alias." },
                new() { IconClass = "bi-person-gear", Title = "Delegated Role-Based Administration", Description = "Grant scoped IT permissions cleanly across departments, shared mailboxes and groups." }
            ],
            TechSpecs =
            [
                new() { IconClass = "bi-journal-check", Title = "Admin Audit Logs", Description = "Account Activity Reporting" },
                new() { IconClass = "bi-lock", Title = "S/MIME & TLS Mail", Description = "Signed Message Encryption" },
                new() { IconClass = "bi-person-lock", Title = "2FA & IP Controls", Description = "Enforced Access Policies" },
                new() { IconClass = "bi-archive", Title = "Policy Retention", Description = "Compliance Mail Archive" },
                new() { IconClass = "bi-shield-lock", Title = "Data Loss Guard", Description = "Restricted Sensitive Sharing" },
                new() { IconClass = "bi-person-badge", Title = "Single Sign-On (SSO)", Description = "Unified Directory Identity" }
            ],
            Audiences =
            [
                new() { IconClass = "bi-buildings", Title = "Mid-Market & Large Firms", Description = "Organise multi-department mailboxes with delegated IT oversight and larger storage." },
                new() { IconClass = "bi-bank", Title = "Finance & Legal Practices", Description = "Support structured retention, access controls and high-volume message history." },
                new() { IconClass = "bi-hospital", Title = "Healthcare & Institutions", Description = "Provision staff, department and administrative accounts cleanly across locations." },
                new() { IconClass = "bi-truck", Title = "Manufacturing & Logistics", Description = "Maintain dependable communication between corporate offices, plants and field teams." },
                new() { IconClass = "bi-mortarboard", Title = "Universities & Schools", Description = "Manage faculty and administrative mailboxes with group distribution lists." },
                new() { IconClass = "bi-globe", Title = "Multi-Brand Organisations", Description = "Consolidate several company domains under one structured email management console." },
                new() { IconClass = "bi-people", Title = "Department & Support Teams", Description = "Work from shared addresses such as sales@ and support@ instead of shared logins." },
                new() { IconClass = "bi-shield-check", Title = "Regulated & Audit-Ready Teams", Description = "Keep email for defined periods with retention and archive policies." },
                new() { IconClass = "bi-sliders", Title = "IT Administrators", Description = "Manage users, aliases and password resets from one admin console." }
            ],
            Packages =
            [
                new EmailPackagePlan
                {
                    Slug = "ent-30",
                    Name = "Enterprise 30 GB",
                    Tagline = "Corporate mailbox allocation with centralised admin console.",
                    PriceDisplay = "₹150 / mailbox / mo",
                    UsdPriceDisplay = "$1.59 / mailbox / mo",
                    BillingPeriod = "1 mo – 12 mo terms (promo starts ₹125/mo) · Excl. 18% GST",
                    MailboxQuantity = "Flexible corporate seats",
                    StorageCapacity = "30 GB per mailbox (expandable)",
                    SupportedDomains = "Multiple corporate domains / aliases",
                    SecuritySummary = "Enhanced anti-spam & malware filtering",
                    BackupSummary = "Optional backup / archiving add-on",
                    SupportLevel = "Priority corporate support",
                    PlanInclusionBadge = "✓ 30 GB + Shared Calendars",
                    Limitations = "Additional 5 GB storage packs at ₹25/mo ($0.26/mo); compliance archiving optional.",
                    IncludedFeatures =
                    [
                        "30 GB mailbox capacity per user",
                        "Centralised admin & user provisioning",
                        "Shared calendars, contacts & distribution lists",
                        "SPF, DKIM & DMARC implementation support",
                        "Priority corporate onboarding"
                    ]
                },
                new EmailPackagePlan
                {
                    Slug = "ent-50",
                    Name = "Enterprise 50 GB",
                    Tagline = "High-capacity 50 GB corporate mailboxes (30 GB base + 20 GB expansion).",
                    PriceDisplay = "₹250 / mailbox / mo",
                    UsdPriceDisplay = "$2.63 / mailbox / mo",
                    BillingPeriod = "1 mo – 12 mo terms · Excl. 18% GST",
                    MailboxQuantity = "Multi-department teams",
                    StorageCapacity = "50 GB per mailbox",
                    SupportedDomains = "Multi-domain + alias routing",
                    SecuritySummary = "Anti-impersonation, policy controls & 2FA enforcement",
                    BackupSummary = "Retention / archiving options where supported",
                    SupportLevel = "Dedicated onboarding engineer & priority escalation",
                    PlanInclusionBadge = "✓ 50 GB + Policy Controls",
                    Limitations = "Includes four 5 GB storage packs (₹25 / $0.26 each) on top of 30 GB Enterprise base.",
                    IsHighlighted = true,
                    HighlightBadge = "CORPORATE PICK",
                    IncludedFeatures =
                    [
                        "50 GB mailbox capacity per user",
                        "Delegated / role-based administration",
                        "Shared mailboxes & departmental groups",
                        "Audit / activity reporting where supported",
                        "Priority escalation support"
                    ]
                },
                new EmailPackagePlan
                {
                    Slug = "ent-custom",
                    Name = "Enterprise Custom",
                    Tagline = "Tailored multi-domain architecture, archiving and hybrid routing.",
                    PriceDisplay = "Custom Quote",
                    UsdPriceDisplay = "Custom Quote",
                    BillingPeriod = "Custom annual agreement · Excl. 18% GST",
                    MailboxQuantity = "Custom volume (100+ users)",
                    StorageCapacity = "Custom / expandable storage blocks",
                    SupportedDomains = "Unlimited domain aliases (platform-dependent)",
                    SecuritySummary = "Custom security policies & access restrictions",
                    BackupSummary = "Dedicated archiving / backup scope",
                    SupportLevel = "Custom SLA & dedicated account team",
                    PlanInclusionBadge = "✓ Custom Multi-Domain Scope",
                    Limitations = "Scoped individually based on infrastructure and compliance requirements.",
                    IncludedFeatures =
                    [
                        "Custom storage & mailbox sizing",
                        "Hybrid routing / split-domain guidance",
                        "Custom retention & compliance review",
                        "Dedicated account onboarding",
                        "Tailored support arrangements"
                    ]
                }
            ],
            Faqs =
            [
                new FaqEntry { Id = "ee-1", Category = "General", Question = "How does Enterprise Email differ from standard Business Email?", Answer = "Enterprise Email provides larger per-mailbox storage (30 GB to 50 GB+), stronger centralised administration, shared calendars/groups, and options for retention or enhanced filtering." },
                new FaqEntry { Id = "ee-2", Category = "General", Question = "Can we manage multiple company domains from one Enterprise Email account?", Answer = "Yes, multi-domain management and alias routing are supported depending on the chosen Enterprise package." },
                new FaqEntry { Id = "ee-3", Category = "Features & Access", Question = "Are email archiving and backup automatically included?", Answer = "Archiving and backup availability depends on the selected Enterprise tier and underlying platform. We clearly specify included retention versus optional backup add-ons before order." },
                new FaqEntry { Id = "ee-4", Category = "Features & Access", Question = "Does Enterprise Email support shared calendars and distribution groups?", Answer = "Yes, shared contacts, team calendars and departmental distribution lists are supported for coordinated team communication." },
                new FaqEntry { Id = "ee-5", Category = "Plans & Billing", Question = "Can we expand mailbox storage blocks later?", Answer = "Yes, additional storage capacity and new user seats can be provisioned as your organisation grows." },
                new FaqEntry { Id = "ee-6", Category = "Plans & Billing", Question = "Can we combine Enterprise Email with ongoing administration support?", Answer = "Yes, our Email Management service can handle ongoing user onboarding, access updates and configuration tasks." }
            ]
        },

        new EmailServiceOffering
        {
            Slug = "google-workspace",
            Name = "Google Workspace",
            Tagline = "Custom-domain Gmail and real-time cloud collaboration",
            ShortDescription = "Custom-domain business Gmail integrated with Google Drive, Docs, Sheets, Slides, Calendar and Google Meet.",
            OverviewHeading = "Business Gmail and collaboration in one connected workspace.",
            OverviewBody = "Google Workspace unites familiar ad-free Gmail on your own domain with real-time cloud productivity apps. Teams can co-edit documents, share Drive folders, schedule meetings in Calendar and host Google Meet video calls from any browser or mobile device under centralised Admin Console governance.",
            BestSuitedFor = "Teams that prefer browser-first collaboration, Shared Drives and real-time document co-editing.",
            RouteUrl = "/google-workspace",
            IconClass = "bi-google",
            LogoImagePath = "/images/logos/google-workspace.svg",
            HeroImagePath = "/images/services/google-workspace-hero.jpg",
            AnnualBillingMonths = 12,
            InclusionNote = "Google Workspace Business editions support up to 300 users (Enterprise has no user limit) and combine custom-domain Gmail with Gemini AI, Drive, Docs, Sheets, Slides, Calendar and Google Meet.",
            KeyFeatures =
            [
                "Custom-domain Gmail with smart search and ad-free inbox",
                "Pooled Google Drive cloud storage (30 GB, 2 TB or 5 TB per user by tier)",
                "Real-time collaboration in Google Docs, Sheets, Slides and Forms",
                "Google Meet HD video meetings (100, 150 or 500 participants by edition)",
                "Shared Drives for team-owned project files (Business & Professional)",
                "Google Calendar for team scheduling and booking pages",
                "Google Admin Console for 2-Step Verification, groups and device controls",
                "Google Vault retention & eDiscovery included on Professional",
                "Gemini AI assistant in Gmail, Docs and Meet (edition-dependent)",
                "Google Chat team messaging",
                "eSignature in Docs and PDFs (Business)",
                "Workspace Migrate tool (listed from Business)"
            ],
            Benefits =
            [
                new() { IconClass = "bi-envelope-at", Title = "Familiar Ad-Free Gmail", Description = "Give staff the Gmail interface they know on your own business domain." },
                new() { IconClass = "bi-cloud-check", Title = "Pooled Cloud Storage", Description = "Pool 30 GB, 2 TB or 5 TB per user across Gmail and Google Drive." },
                new() { IconClass = "bi-file-earmark-richtext", Title = "Live Co-Editing", Description = "Co-edit Docs, Sheets and Slides live without emailing file copies." },
                new() { IconClass = "bi-camera-video", Title = "Built-In Google Meet", Description = "Start video meetings right from Calendar or Gmail with scaled limits." },
                new() { IconClass = "bi-shield-lock", Title = "Admin Console & Vault", Description = "Enforce 2-Step Verification, endpoint rules and Vault archiving." },
                new() { IconClass = "bi-calendar-check", Title = "Shared Calendars & Booking", Description = "Coordinate team availability and share booking pages with clients." },
                new() { IconClass = "bi-stars", Title = "Gemini AI Assistant", Description = "Draft and summarise in Gmail and Docs; business chats stay private." },
                new() { IconClass = "bi-pen", Title = "eSignature in Docs & PDFs", Description = "Request and collect eSignatures in Docs and PDFs on Business." },
                new() { IconClass = "bi-headset", Title = "99.9% Uptime & 24/7 Support", Description = "Backed by 99.9% guaranteed business email uptime and 24/7 support." },
                new() { IconClass = "bi-envelope-paper", Title = "Mail Merge & Custom Email Layouts", Description = "Send personalised campaigns and layouts starting from Business." },
                new() { IconClass = "bi-arrow-left-right", Title = "Workspace Migrate Tool", Description = "Transfer existing mail and files smoothly from Business up." },
                new() { IconClass = "bi-globe", Title = "Enterprise Data Regions", Description = "Choose data storage regions and AI Drive tagging on Enterprise editions." }
            ],
            SecurityHighlights =
            [
                new() { IconClass = "bi-shield-exclamation", Title = "Gmail Phishing & Malware Shield", Description = "Google-grade filtering stops malicious attachments and spoofing before reaching staff inboxes." },
                new() { IconClass = "bi-patch-check", Title = "Verified Workspace DNS Records", Description = "Aligned MX, SPF, DKIM and DMARC setup keeps outbound corporate mail trusted across domains." },
                new() { IconClass = "bi-person-check", Title = "Central Admin Console Governance", Description = "Enforce 2-Step Verification, endpoint controls and group policies from one console." }
            ],
            TechSpecs =
            [
                new() { IconClass = "bi-shield-lock", Title = "Zero-Trust Access", Description = "VPN-Free Security Model" },
                new() { IconClass = "bi-archive", Title = "Google Vault", Description = "Retention & eDiscovery" },
                new() { IconClass = "bi-eye-slash", Title = "Enterprise DLP", Description = "Context-Aware Controls" },
                new() { IconClass = "bi-lock", Title = "S/MIME Encryption", Description = "Enterprise Gmail Security" },
                new() { IconClass = "bi-headset", Title = "99.9% Uptime SLA", Description = "24/7 Cloud Reliability" },
                new() { IconClass = "bi-globe", Title = "Data Regions", Description = "Enterprise Storage Choice" }
            ],
            Audiences =
            [
                new() { IconClass = "bi-lightning", Title = "Fast-Moving Startups", Description = "Launch custom Gmail, Calendar, Meet and Drive within minutes for remote teams." },
                new() { IconClass = "bi-laptop", Title = "Browser-First Companies", Description = "Eliminate local file-version conflicts with Shared Drives and cloud Docs." },
                new() { IconClass = "bi-palette", Title = "Creative & Digital Agencies", Description = "Share large assets via 2 TB–5 TB pooled Drive storage and review decks live." },
                new() { IconClass = "bi-diagram-3", Title = "Distributed Teams", Description = "Collaborate across cities and time zones with Meet, Chat and shared calendars." },
                new() { IconClass = "bi-shield", Title = "Compliance-Minded SMBs", Description = "Retain and search company mail and Drive records using Google Vault on Plus." },
                new() { IconClass = "bi-journal-check", Title = "Education & Training", Description = "Run live workshops in Meet with Drive collaboration and shared calendars." },
                new() { IconClass = "bi-bank", Title = "Financial Services Firms", Description = "Use Vault, DLP and S/MIME on higher editions to manage sensitive communications." },
                new() { IconClass = "bi-briefcase", Title = "Professional Services Firms", Description = "Collaborate on client documents and sign agreements with eSignature." },
                new() { IconClass = "bi-buildings", Title = "Large Enterprises", Description = "Enterprise edition has no user limit and adds DLP, Context-Aware Access and enhanced support." }
            ],
            Packages =
            [
                new EmailPackagePlan
                {
                    Slug = "gw-starter",
                    Name = "Basic",
                    Tagline = "Secure custom business email, 30 GB pooled storage and Gemini AI in Gmail.",
                    PriceDisplay = "₹270 / user / mo",
                    UsdPriceDisplay = "$3.20 / user / mo",
                    BillingPeriod = "Billed ₹3,240 / year · Excl. 18% GST",
                    MailboxQuantity = "Up to 300 users",
                    StorageCapacity = "30 GB pooled storage per user",
                    SupportedDomains = "Primary + secondary/alias domains",
                    SecuritySummary = "Standard security & management controls, 2-Step Verification",
                    BackupSummary = "Google Drive cloud sync (Vault in Professional+)",
                    SupportLevel = "Workspace setup & DNS onboarding support",
                    PlanInclusionBadge = "✓ 30 GB Pooled + Gemini in Gmail",
                    Limitations = "Includes Gemini AI assistant in Gmail and Google Vids; video meetings up to 100 participants.",
                    IncludedFeatures =
                    [
                        "Secure custom business email (you@your-company.com)",
                        "30 GB pooled storage per person across Gmail & Drive",
                        "Gemini AI assistant in Gmail & AI-powered Workspace Studio flows",
                        "Video meetings up to 100 participants + Google Vids",
                        "Full suite: Calendar, Meet, Chat, Drive, Docs, Sheets, Slides, Forms & Sites",
                        "Security and management controls (up to 300 users)"
                    ]
                },
                new EmailPackagePlan
                {
                    Slug = "gw-standard",
                    Name = "Business",
                    Tagline = "2 TB pooled storage, Shared Drives, Gemini across Workspace and 150-participant Meet.",
                    PriceDisplay = "₹1,080 / user / mo",
                    UsdPriceDisplay = "$12.80 / user / mo",
                    BillingPeriod = "Billed ₹12,960 / year · Excl. 18% GST",
                    MailboxQuantity = "Up to 300 users",
                    StorageCapacity = "2 TB pooled storage per user",
                    SupportedDomains = "Primary + secondary/alias domains",
                    SecuritySummary = "Enhanced Workspace security & Shared Drive access controls",
                    BackupSummary = "Shared Drives & Google Workspace Migrate tool",
                    SupportLevel = "Priority onboarding & Workspace setup support",
                    PlanInclusionBadge = "✓ 2 TB Pooled + Meet Recording",
                    Limitations = "Includes 65x more storage than Basic, Shared Drives, eSignature and NotebookLM access.",
                    IsHighlighted = true,
                    HighlightBadge = "MOST POPULAR",
                    IncludedFeatures =
                    [
                        "All of Basic, plus custom email layouts & mail merge",
                        "2 TB pooled storage per person + Shared Drives",
                        "Gemini AI assistant in Gmail, Docs, Sheets, Slides, Meet & NotebookLM",
                        "Video meetings up to 150 participants + recording & noise cancellation",
                        "Appointment booking pages & eSignature with Docs and PDFs",
                        "Google Workspace Migrate tool for data migration"
                    ]
                },
                new EmailPackagePlan
                {
                    Slug = "gw-plus",
                    Name = "Professional",
                    Tagline = "5 TB pooled storage, Google Vault archiving, eDiscovery and 500-participant Meet.",
                    PriceDisplay = "₹1,700 / user / mo",
                    UsdPriceDisplay = "$20.20 / user / mo",
                    BillingPeriod = "Billed ₹20,400 / year · Excl. 18% GST",
                    MailboxQuantity = "Up to 300 users",
                    StorageCapacity = "5 TB pooled storage per user",
                    SupportedDomains = "Multi-domain management",
                    SecuritySummary = "Enhanced security, advanced endpoint management & Context-Aware Access",
                    BackupSummary = "Google Vault — retain, archive, and search data (eDiscovery)",
                    SupportLevel = "Dedicated Admin Console care",
                    PlanInclusionBadge = "✓ 5 TB Pooled + Google Vault",
                    Limitations = "Supports up to 300 users with Vault retention, eDiscovery & 500-participant Meet.",
                    IncludedFeatures =
                    [
                        "All of Business, plus enhanced security & compliance",
                        "5 TB pooled storage per user across Gmail & Drive",
                        "Video meetings up to 500 participants + attendance tracking",
                        "Google Vault — retain, archive, and search company data",
                        "Enhanced security and advanced endpoint management",
                        "Full Gemini AI across Workspace apps & eSignature tools"
                    ]
                },
                new EmailPackagePlan
                {
                    Slug = "gw-enterprise",
                    Name = "Enterprise",
                    Tagline = "5 TB+ pooled storage, S/MIME encryption, DLP and 1,000-participant live streaming.",
                    PriceDisplay = "₹3,700 / user / mo",
                    UsdPriceDisplay = "$43.90 / user / mo",
                    BillingPeriod = "Billed ₹44,400 / year · Excl. 18% GST",
                    MailboxQuantity = "No minimum or maximum user limit",
                    StorageCapacity = "5 TB pooled storage per user (upgrade for more)",
                    SupportedDomains = "Multi-domain & Enterprise Data Regions",
                    SecuritySummary = "S/MIME encryption, Data loss prevention (DLP), Cloud Identity Premium",
                    BackupSummary = "Google Vault retention, archiving, eDiscovery & AI classification",
                    SupportLevel = "Standard / Enhanced / Premium 24/7 support options",
                    PlanInclusionBadge = "✓ Unlimited Users + S/MIME & DLP",
                    Limitations = "No user cap; includes Enterprise Data Regions, Cloud Identity Premium & AI classification for Drive.",
                    IncludedFeatures =
                    [
                        "5 TB pooled storage per user (or upgrade for more)",
                        "Secure custom business email + S/MIME encryption",
                        "Video meetings with in-domain live streaming, 1,000 participants",
                        "Data loss prevention (DLP), Google Vault & AI classification for Drive",
                        "Cloud Identity Premium & advanced endpoint management",
                        "Enterprise Data Regions, no user limit & 24/7 support options"
                    ]
                }
            ],
            Faqs =
            [
                new FaqEntry { Id = "gw-1", Category = "General", Question = "What is the user limit on Google Workspace Basic, Business and Professional?", Answer = "Google Workspace Basic, Business and Professional support up to 300 users per organization. Larger organizations require Google Workspace Enterprise editions." },
                new FaqEntry { Id = "gw-2", Category = "General", Question = "Can we mix different Google Workspace editions on the same domain?", Answer = "Mixing editions depends on Google licensing eligibility and organizational structure; our team can advise before provisioning." },
                new FaqEntry { Id = "gw-3", Category = "Features & Access", Question = "How does pooled storage work in Google Workspace?", Answer = "Each Basic (30 GB), Business (2 TB) or Professional (5 TB) user license adds to your organization's shared Drive and Gmail storage pool." },
                new FaqEntry { Id = "gw-4", Category = "Features & Access", Question = "Which tier includes Shared Drives and Google Vault?", Answer = "Shared Drives and Meet recording start on Business, while Google Vault archiving, legal hold and eDiscovery are included in Professional." },
                new FaqEntry { Id = "gw-5", Category = "Plans & Billing", Question = "Are Google Workspace prices inclusive of GST?", Answer = "Standard India SaaS rates shown exclude 18% GST, which applies on billing and can be claimed as ITC for GST-registered businesses." },
                new FaqEntry { Id = "gw-6", Category = "Plans & Billing", Question = "Is flexible monthly billing available alongside annual commitments?", Answer = "Flexible month-to-month plans are typically available at a higher per-user rate than annual commitments." }
            ]
        },

        new EmailServiceOffering
        {
            Slug = "microsoft-365",
            Name = "Microsoft 365",
            Tagline = "Exchange Online, Outlook, Teams and Microsoft Office apps",
            ShortDescription = "Enterprise-grade Exchange Online mailboxes paired with Outlook, 1 TB OneDrive storage, Teams and Office applications.",
            OverviewHeading = "Business email and familiar productivity tools from Microsoft.",
            OverviewBody = "Microsoft 365 combines domain-based business email with trusted Microsoft collaboration tools. Start with 10 GB on Email Essentials, step up to 50 GB storage with Email Plus, or unlock Microsoft 365 Online web apps (Word, Excel, PowerPoint) and Microsoft Teams on Online Business Essentials.",
            BestSuitedFor = "Organizations wanting Microsoft 365 domain email, up to 400 aliases, Teams and web Office apps.",
            RouteUrl = "/microsoft-365",
            IconClass = "bi-microsoft",
            LogoImagePath = "/images/logos/microsoft-365.svg",
            HeroImagePath = "/images/services/microsoft-365-hero.jpg",
            AnnualBillingMonths = 12,
            InclusionNote = "Every Microsoft 365 Business Email plan includes domain-based email, up to 400 email aliases, device sync across phone, tablet or desktop, shared online calendars, and world-class spam filtering.",
            KeyFeatures =
            [
                "10 GB (Email Essentials) or 50 GB (Email Plus & Online Business Essentials) storage",
                "Use your domain name for your email address (you@yourdomain.com)",
                "Up to 400 email aliases included across every plan",
                "Sync across phone, tablet, or desktop devices instantaneously",
                "Shared online calendars & contact management",
                "World-class spam filtering and data security",
                "Microsoft 365 Online web apps (Word, Excel, PowerPoint) in Online Business Essentials",
                "Microsoft Teams chat, meetings and collaboration in Online Business Essentials",
                "Copilot Chat on Business Basic; Copilot in Office apps on higher plans",
                "1 TB OneDrive storage per user",
                "100 GB primary mailbox with archive mailbox",
                "Desktop apps on up to 5 PCs/Macs, 5 tablets and 5 phones (Standard and Premium)"
            ],
            Benefits =
            [
                new() { IconClass = "bi-envelope-check", Title = "10 GB to 50 GB Mailboxes", Description = "Choose 10 GB Essentials or 5x storage (50 GB) on Email Plus and Online." },
                new() { IconClass = "bi-window-desktop", Title = "Microsoft 365 Web Apps", Description = "Use Word, Excel and PowerPoint online alongside your business email." },
                new() { IconClass = "bi-envelope-plus", Title = "Up to 400 Email Aliases", Description = "Create department and role aliases across your domain at no extra cost." },
                new() { IconClass = "bi-camera-video", Title = "Microsoft Teams Included", Description = "Meet, chat and collaborate with staff and clients in Business Essentials." },
                new() { IconClass = "bi-shield-check", Title = "Spam Filtering & Security", Description = "Protect every corporate inbox with enterprise spam and security checks." },
                new() { IconClass = "bi-calendar2-check", Title = "Cross-Device Sync & Calendars", Description = "Sync mail, contacts and shared calendars cleanly across every device." },
                new() { IconClass = "bi-stars", Title = "Copilot AI Assistance", Description = "Use Copilot Chat on Basic and Copilot across Office apps on upper plans." },
                new() { IconClass = "bi-cloud-arrow-up", Title = "1 TB OneDrive Per User", Description = "Store and share files with 1 TB OneDrive cloud storage on Business plans." },
                new() { IconClass = "bi-archive", Title = "Online Archive Mailbox", Description = "Pair a 100 GB inbox with a 50 GB or 1.5 TB archive on Business Premium." },
                new() { IconClass = "bi-laptop", Title = "Desktop Office Apps on 5 Devices", Description = "Install desktop Office apps on 5 PCs/Macs, 5 tablets and 5 phones." },
                new() { IconClass = "bi-link-45deg", Title = "Time-of-Click Link Protection", Description = "Defender scans destination URLs at click time to block malicious links." },
                new() { IconClass = "bi-headset", Title = "99% Uptime Guarantee & Support", Description = "Backed by a 99% uptime guarantee and ongoing Microsoft 365 support." }
            ],
            SecurityHighlights =
            [
                new() { IconClass = "bi-shield-check", Title = "Exchange Threat & Spam Filtering", Description = "World-class inbound filtering protects every mailbox against spam waves and phishing links." },
                new() { IconClass = "bi-patch-check", Title = "Custom-Domain DNS Alignment", Description = "Guided SPF, DKIM and DMARC verification establishes trusted outbound delivery for your brand." },
                new() { IconClass = "bi-people", Title = "Unified Tenant & Role Controls", Description = "Manage up to 400 aliases, shared calendars and user access centrally across devices." }
            ],
            TechSpecs =
            [
                new() { IconClass = "bi-link-45deg", Title = "Time-of-Click URLs", Description = "Defender Link Protection" },
                new() { IconClass = "bi-shield-lock", Title = "Purview DLP Guard", Description = "Email & File Protection" },
                new() { IconClass = "bi-laptop", Title = "Intune & Defender", Description = "Device & Endpoint Security" },
                new() { IconClass = "bi-archive", Title = "Archive Mailboxes", Description = "50 GB – 1.5 TB Retention" },
                new() { IconClass = "bi-check2-circle", Title = "99% Uptime SLA", Description = "Always-On Cloud Reliability" },
                new() { IconClass = "bi-phone", Title = "5-Device MFA Sync", Description = "Secured Mobile & Desktop" }
            ],
            Audiences =
            [
                new() { IconClass = "bi-file-earmark-spreadsheet", Title = "Finance & Operations Teams", Description = "Rely on 50 GB mailboxes, shared calendars and web Excel/Word collaboration." },
                new() { IconClass = "bi-building", Title = "Corporate Offices", Description = "Standardise on custom-domain email, Microsoft Teams and shared online calendars." },
                new() { IconClass = "bi-briefcase", Title = "Consulting & Audit Firms", Description = "Collaborate on Word proposals and Excel workbooks with Online Business Essentials." },
                new() { IconClass = "bi-person-workspace", Title = "Hybrid & Field Teams", Description = "Sync emails, contacts and appointments instantaneously across phone, tablet and desktop." },
                new() { IconClass = "bi-shield-check", Title = "Security-Focused Firms", Description = "Protect business email with world-class spam filtering and data security." },
                new() { IconClass = "bi-diagram-3", Title = "Growing Teams", Description = "Create up to 400 email aliases per plan for departments, projects and roles." },
                new() { IconClass = "bi-building", Title = "Small & Mid-Sized Businesses", Description = "Business plans are built for organisations of 1 to 300 users." },
                new() { IconClass = "bi-shield-lock", Title = "Security-Conscious Businesses", Description = "Add Defender, Intune and Purview DLP on Business Premium." },
                new() { IconClass = "bi-folder2-open", Title = "Document-Heavy Teams", Description = "Keep large file libraries with 1 TB of OneDrive per user." }
            ],
            Packages =
            [
                new EmailPackagePlan
                {
                    Slug = "m365-essentials",
                    Name = "Small Biz",
                    Tagline = "Domain-based email that helps build your brand and shows the world you mean business.",
                    PriceDisplay = "₹399 / user / mo",
                    UsdPriceDisplay = "$4.75 / user / mo",
                    BillingPeriod = "1-yr term: ₹4,788 / year · Excl. 18% GST",
                    MailboxQuantity = "Per user",
                    StorageCapacity = "10 GB email storage (approx 50,000 emails)",
                    SupportedDomains = "Custom domain + up to 400 email aliases",
                    SecuritySummary = "World-class spam filtering & data security",
                    BackupSummary = "Shared online calendars & cross-device sync",
                    SupportLevel = "Setup, DNS & onboarding assistance",
                    PlanInclusionBadge = "✓ 10 GB Mail + 400 Email Aliases",
                    Limitations = "Standard annual rate ₹399/user/mo (₹4,788/yr); includes webmail/device sync without Microsoft Office web apps.",
                    IncludedFeatures =
                    [
                        "10 GB email storage (approx 50,000 emails)",
                        "Use your domain name for email (you@yourdomain.com)",
                        "Up to 400 email aliases included",
                        "Sync across phone, tablet, or desktop devices",
                        "Shared online calendars & contacts",
                        "World-class spam filtering and data security"
                    ]
                },
                new EmailPackagePlan
                {
                    Slug = "m365-email-plus",
                    Name = "SME",
                    Tagline = "Get 5x the storage of Small Biz for all your correspondence, contacts, and calendars.",
                    PriceDisplay = "₹499 / user / mo",
                    UsdPriceDisplay = "$5.95 / user / mo",
                    BillingPeriod = "1-yr term: ₹5,988 / year · Excl. 18% GST",
                    MailboxQuantity = "Per user",
                    StorageCapacity = "50 GB total email storage (approx 2,50,000 emails)",
                    SupportedDomains = "Custom domain + up to 400 email aliases",
                    SecuritySummary = "World-class spam filtering & data security",
                    BackupSummary = "Shared online calendars & cross-device sync",
                    SupportLevel = "Priority DNS & mailbox setup support",
                    PlanInclusionBadge = "✓ 50 GB Mail (5x Storage)",
                    Limitations = "Standard annual rate ₹499/user/mo (₹5,988/yr); expanded 50 GB mailbox storage for heavy email use.",
                    IncludedFeatures =
                    [
                        "50 GB total email storage (approx 2,50,000 emails)",
                        "Use your domain name for email (you@yourdomain.com)",
                        "Up to 400 email aliases included",
                        "Sync across phone, tablet, or desktop devices",
                        "Shared online calendars & contacts",
                        "World-class spam filtering and data security"
                    ]
                },
                new EmailPackagePlan
                {
                    Slug = "m365-online-essentials",
                    Name = "Corporate",
                    Tagline = "Pair Professional Email with trusted Microsoft 365 web apps like Word, Excel, and PowerPoint.",
                    PriceDisplay = "₹499 / user / mo",
                    UsdPriceDisplay = "$5.95 / user / mo",
                    BillingPeriod = "1-yr term: ₹5,988 / year · Excl. 18% GST",
                    MailboxQuantity = "Per user",
                    StorageCapacity = "50 GB total email storage (approx 2,50,000 emails)",
                    SupportedDomains = "Custom domain + up to 400 email aliases",
                    SecuritySummary = "World-class spam filtering & data security",
                    BackupSummary = "Shared online calendars & cross-device sync",
                    SupportLevel = "Priority tenant, Teams & DNS setup support",
                    PlanInclusionBadge = "✓ 50 GB + Teams & Web Office Apps",
                    Limitations = "Standard annual rate ₹499/user/mo (₹5,988/yr); includes Microsoft 365 Online web apps and Teams.",
                    IsHighlighted = true,
                    HighlightBadge = "RECOMMENDED",
                    IncludedFeatures =
                    [
                        "50 GB total email storage (approx 2,50,000 emails)",
                        "Use your domain name for email (you@yourdomain.com)",
                        "Microsoft 365 Online: Word, Excel & PowerPoint web apps",
                        "Meet, chat & collaborate with Microsoft Teams",
                        "Up to 400 email aliases & shared online calendars",
                        "Sync across devices + world-class spam filtering & security"
                    ]
                }
            ],
            Faqs =
            [
                new FaqEntry { Id = "m365-1", Category = "General", Question = "What is the difference between Microsoft 365 Small Biz and SME?", Answer = "Microsoft 365 Small Biz includes 10 GB email storage (approx 50,000 emails), while SME upgrades storage 5x to 50 GB (approx 2,50,000 emails). Both include custom-domain email, up to 400 aliases, shared calendars and cross-device sync." },
                new FaqEntry { Id = "m365-2", Category = "General", Question = "What does Microsoft 365 Corporate add?", Answer = "Microsoft 365 Corporate includes 50 GB email storage plus Microsoft 365 Online web apps (Word, Excel, PowerPoint) and Microsoft Teams for meetings, chat and collaboration." },
                new FaqEntry { Id = "m365-3", Category = "Features & Access", Question = "How many email aliases are included?", Answer = "Every Microsoft 365 Business Email plan includes up to 400 email aliases along with shared online calendars and instant sync across phone, tablet and desktop." },
                new FaqEntry { Id = "m365-4", Category = "Features & Access", Question = "How much storage is included in each Microsoft 365 plan?", Answer = "Small Biz provides 10 GB per user, while SME and Corporate each provide 50 GB total email storage per user." },
                new FaqEntry { Id = "m365-5", Category = "Plans & Billing", Question = "How is yearly pricing calculated for Microsoft 365 plans?", Answer = "Small Biz (₹399/mo) bills at ₹4,788/year, and SME and Corporate (₹499/mo) bill at ₹5,988/year on a 1-year term (excl. 18% GST)." },
                new FaqEntry { Id = "m365-6", Category = "Plans & Billing", Question = "Are Microsoft 365 prices shown inclusive of 18% GST?", Answer = "All listed INR rates exclude 18% GST, which applies separately on billing." }
            ]
        },

        new EmailServiceOffering
        {
            Slug = "zoho-mail",
            Name = "Zoho Mail",
            Tagline = "Ad-free business email with centralised Admin Console",
            ShortDescription = "Privacy-first custom-domain email featuring Zoho Admin Console, encryption, email retention and optional Zoho Workplace apps.",
            OverviewHeading = "Organized business email with centralized administration.",
            OverviewBody = "Zoho Mail delivers clean, ad-free custom-domain email engineered for privacy and strong IT administration. Manage multiple domains, routing policies, 2FA security and user groups inside the Zoho Admin Console—or choose Zoho Workplace to bundle WorkDrive, Writer, Sheet, Cliq and Meeting.",
            BestSuitedFor = "Businesses seeking privacy-focused domain email, granular admin controls and optional Zoho Workplace integration.",
            RouteUrl = "/zoho-mail",
            IconClass = "bi-mailbox2",
            LogoImagePath = "/images/logos/zoho-mail.svg",
            HeroImagePath = "/images/services/zoho-mail-hero.jpg",
            AnnualBillingMonths = 12,
            InclusionNote = "Zoho Mail and Zoho Workplace paid editions provide enterprise-grade custom email, Trident unified desktop app, iOS/Android mobile apps, AI assistant (Zia), and Identity Management & MFA App.",
            KeyFeatures =
            [
                "100% ad-free business email with AES-256 at-rest and TLS in-transit encryption",
                "Centralised Zoho Admin Console for domains, aliases, groups and routing rules",
                "IMAP, POP and ActiveSync access across all paid Zoho Mail & Workplace tiers",
                "Zoho Streams inbox collaboration for internal comments without forwarding clutter",
                "S/MIME encryption, retention policies and eDiscovery on Mail Premium",
                "Option to bundle Zoho WorkDrive, Writer, Sheet, Cliq and Meeting in Workplace",
                "Two-factor authentication (2FA), IP restrictions and audit logs",
                "Trident unified desktop app and Zoho mobile apps for iOS and Android",
                "IMAP and POP migration plus Outlook Exchange server migration",
                "Calendar, Contacts, ToDo, Notes and Bookmarks inside the inbox",
                "Zapier integration with 750+ third-party apps",
                "Group email accounts with moderators and members"
            ],
            Benefits =
            [
                new() { IconClass = "bi-shield-lock", Title = "Ad-Free & Privacy Focused", Description = "Ad-free business inboxes with encryption at rest and in transit." },
                new() { IconClass = "bi-sliders2", Title = "Granular Admin Console", Description = "Manage quotas, 2FA, mail routing, retention and audit logs centrally." },
                new() { IconClass = "bi-cash-stack", Title = "Predictable Tiered Pricing", Description = "Start lean on Basic (5 GB / 10 GB) or scale to Business and Professional." },
                new() { IconClass = "bi-chat-dots", Title = "Streams Inbox Collaboration", Description = "Tag teammates on email threads internally instead of long CC chains." },
                new() { IconClass = "bi-archive", Title = "Built-In Retention & eDiscovery", Description = "Archive messages and run compliance searches on Professional." },
                new() { IconClass = "bi-boxes", Title = "Seamless Zoho Integrations", Description = "Connect company mail directly with Zoho CRM, Books, Desk and Workplace." },
                new() { IconClass = "bi-arrow-left-right", Title = "Flexible Migration Options", Description = "Migrate over IMAP, POP or Exchange with assistance for 50+ users." },
                new() { IconClass = "bi-share", Title = "Shared Drafts, Emails & Folders", Description = "Share drafts, threads and folders cleanly without extra forwarding." },
                new() { IconClass = "bi-plug", Title = "Zapier & 750+ App Integrations", Description = "Connect business mailboxes to 750+ external apps through Zapier." },
                new() { IconClass = "bi-gift", Title = "Free Plan for Up to 5 Users", Description = "Start small with 5 users at 5 GB each, including Mail, Calendar and ToDo." },
                new() { IconClass = "bi-calendar-check", Title = "In-Inbox Calendar, Tasks & Notes", Description = "Organise Calendar, Contacts, ToDo, Notes and Bookmarks right in Mail." },
                new() { IconClass = "bi-paperclip", Title = "Attachment Preview & Cloud Upload", Description = "Browse attachments by type, preview live and upload files to cloud." }
            ],
            SecurityHighlights =
            [
                new() { IconClass = "bi-shield-exclamation", Title = "Ad-Free Anti-Spam & Threat Defense", Description = "Privacy-first business inboxes block tracking, phishing and malicious payloads without ads." },
                new() { IconClass = "bi-patch-check", Title = "Domain DNS & IP Restriction Setup", Description = "Combine SPF, DKIM and DMARC alignment with IP-based login rules inside Zoho Admin Console." },
                new() { IconClass = "bi-person-lock", Title = "Two-Factor & Audit Governance", Description = "Control account permissions, audit logs and password security from one centralised console." }
            ],
            TechSpecs =
            [
                new() { IconClass = "bi-shield-lock", Title = "AES-256 & TLS Mail", Description = "Encrypted Rest & Transit" },
                new() { IconClass = "bi-key", Title = "S/MIME Signing", Description = "Premium Message Security" },
                new() { IconClass = "bi-archive", Title = "eDiscovery Archive", Description = "Mail Retention & Search" },
                new() { IconClass = "bi-phone", Title = "Mobile Access Ctrl", Description = "Professional Device Care" },
                new() { IconClass = "bi-shield-check", Title = "Mail DLP (Beta)", Description = "Premium & Pro Protection" },
                new() { IconClass = "bi-headset", Title = "99.9% Uptime SLA", Description = "24x7 Workplace Reliability" }
            ],
            Audiences =
            [
                new() { IconClass = "bi-shield-check", Title = "Privacy-Conscious Teams", Description = "Choose an ad-free mail platform with encryption and regional data-centre options." },
                new() { IconClass = "bi-cash-coin", Title = "Cost-Efficient SMBs", Description = "Run full IMAP/POP custom-domain mailboxes cleanly on predictable annual plans." },
                new() { IconClass = "bi-diagram-3", Title = "Zoho CRM & Books Users", Description = "Link customer threads directly inside Zoho business applications." },
                new() { IconClass = "bi-people", Title = "Multi-Department Teams", Description = "Coordinate shared mailboxes, aliases and Streams discussions without clutter." },
                new() { IconClass = "bi-file-earmark-lock", Title = "Compliance & Audit Teams", Description = "Retain mailboxes and perform eDiscovery searches on Professional." },
                new() { IconClass = "bi-window-stack", Title = "Suite Consolidators", Description = "Adopt Zoho Workplace for unified mail, chat, video meetings and cloud drives." },
                new() { IconClass = "bi-arrow-left-right", Title = "Teams Migrating From Other Mail Systems", Description = "Move over IMAP, POP or Outlook Exchange server mail." },
                new() { IconClass = "bi-plug", Title = "Automation-Minded Teams", Description = "Connect mail to 750+ apps through Zapier." },
                new() { IconClass = "bi-buildings", Title = "Large Enterprises", Description = "Workplace Enterprise offers custom limits and pooled mail storage for 1,000+ users." }
            ],
            Packages =
            [
                new EmailPackagePlan
                {
                    Slug = "zoho-workplace-standard",
                    Name = "Business",
                    Tagline = "30 GB business mail + 100 GB/team WorkDrive, office suite, Cliq & Meeting.",
                    PriceDisplay = "₹99 / user / mo",
                    UsdPriceDisplay = "$3.00 / user / mo",
                    BillingPeriod = "Billed annually (₹1,188 / year) · Excl. 18% GST",
                    MailboxQuantity = "Any team size",
                    StorageCapacity = "30 GB mail/user + 100 GB/team WorkDrive",
                    SupportedDomains = "Multiple domains & aliases",
                    SecuritySummary = "Identity Management & MFA App + Vault Password Manager",
                    BackupSummary = "WorkDrive file sync & versioning",
                    SupportLevel = "24x7 support & Workplace onboarding",
                    PlanInclusionBadge = "✓ 30 GB Mail + 100 GB Team Storage",
                    Limitations = "100 GB team storage for 3–10 users (+10 GB per new user; <3 users get 10 GB/user).",
                    IsHighlighted = true,
                    HighlightBadge = "BEST VALUE",
                    IncludedFeatures =
                    [
                        "30 GB mail storage per user + 100 GB/team WorkDrive storage",
                        "Products: Mail, Calendar, WorkDrive, ToDo, Writer, Sheet, Show",
                        "Includes Cliq chat, Meeting video calls, Vault & Directory",
                        "Trident unified desktop app + Mobile & Desktop Apps",
                        "AI assistant (Zia), Unified Communication & Office Suite"
                    ]
                },
                new EmailPackagePlan
                {
                    Slug = "zoho-lite-5gb",
                    Name = "Basic (5 GB)",
                    Tagline = "Enterprise-grade custom email with 5 GB mail storage per user.",
                    PriceDisplay = "₹59 / user / mo",
                    UsdPriceDisplay = "$1.00 / user / mo",
                    BillingPeriod = "Billed annually (₹708 / year) · No monthly plan · Excl. 18% GST",
                    MailboxQuantity = "Any team size",
                    StorageCapacity = "5 GB mail storage per user",
                    SupportedDomains = "Multiple domains & domain aliases",
                    SecuritySummary = "Identity Management & MFA App, TLS & spam protection",
                    BackupSummary = "Standard mailbox recovery (eProtect in Professional+)",
                    SupportLevel = "24x7 support & Admin Console onboarding",
                    PlanInclusionBadge = "✓ 5 GB Mail + Trident Desktop App",
                    Limitations = "Billed annually only (no monthly plan). File storage N/A; migration agent for 50+ users.",
                    IncludedFeatures =
                    [
                        "5 GB mail storage per user (Enterprise-grade custom email)",
                        "Products: Mail, Calendar, ToDo, Directory & Cliq (Free)",
                        "Trident unified desktop app + iOS & Android mobile apps",
                        "AI assistant (Zia), Identity Management & MFA App",
                        "eWidget, Developer Space & Bulk transactional emails (CPaaS)"
                    ]
                },
                new EmailPackagePlan
                {
                    Slug = "zoho-lite-10gb",
                    Name = "Basic (10 GB)",
                    Tagline = "Enterprise-grade custom email with expanded 10 GB mail storage per user.",
                    PriceDisplay = "₹75 / user / mo",
                    UsdPriceDisplay = "$1.25 / user / mo",
                    BillingPeriod = "Billed annually (₹900 / year) · No monthly plan · Excl. 18% GST",
                    MailboxQuantity = "Any team size",
                    StorageCapacity = "10 GB mail storage per user",
                    SupportedDomains = "Multiple domains & domain aliases",
                    SecuritySummary = "Identity Management & MFA App, TLS & spam protection",
                    BackupSummary = "Standard mailbox recovery (eProtect in Professional+)",
                    SupportLevel = "24x7 support & Admin Console onboarding",
                    PlanInclusionBadge = "✓ 10 GB Mail + Trident Desktop App",
                    Limitations = "Billed annually only (no monthly plan). File storage N/A; migration agent for 50+ users.",
                    IncludedFeatures =
                    [
                        "10 GB mail storage per user (Enterprise-grade custom email)",
                        "Products: Mail, Calendar, ToDo, Directory & Cliq (Free)",
                        "Trident unified desktop app + iOS & Android mobile apps",
                        "AI assistant (Zia), Identity Management & MFA App",
                        "eWidget, Developer Space & Bulk transactional emails (CPaaS)"
                    ]
                },
                new EmailPackagePlan
                {
                    Slug = "zoho-premium",
                    Name = "Professional",
                    Tagline = "50 GB mail + 50 GB retention storage/user, eDiscovery, S/MIME and DLP.",
                    PriceDisplay = "₹199 / user / mo",
                    UsdPriceDisplay = "$4.00 / user / mo",
                    BillingPeriod = "Billed annually (₹2,388 / year) · No monthly plan · Excl. 18% GST",
                    MailboxQuantity = "Any team size",
                    StorageCapacity = "50 GB mail/user + 50 GB retention storage/user",
                    SupportedDomains = "Multi-domain + white-labeling & custom login",
                    SecuritySummary = "S/MIME, Mail Data Loss Prevention (Beta) & Mobile Access Management",
                    BackupSummary = "Email Retention, eDiscovery (eProtect) & backup included",
                    SupportLevel = "24x7 support & compliance setup guidance",
                    PlanInclusionBadge = "✓ Retention, eDiscovery & S/MIME",
                    Limitations = "Billed annually only (no monthly plan). Includes 1 GB huge attachments & eProtect compliance tools.",
                    IncludedFeatures =
                    [
                        "50 GB mail storage + 50 GB retention storage per user",
                        "Email Retention, eDiscovery (eProtect) & Mail DLP (Beta)",
                        "S/MIME encryption, PGP & Mobile Access Management",
                        "Products: Mail, Calendar, ToDo, eProtect, Directory & Cliq (Free)",
                        "Trident desktop app, White-labeling & 1 GB attachments"
                    ]
                },
                new EmailPackagePlan
                {
                    Slug = "zoho-workplace-professional",
                    Name = "Enterprise",
                    Tagline = "100 GB mail + 100 GB retention/user, 1 TB/team WorkDrive, Connect intranet & eProtect.",
                    PriceDisplay = "₹399 / user / mo",
                    UsdPriceDisplay = "$6.00 / user / mo",
                    BillingPeriod = "Billed annually (₹4,788 / year) · Excl. 18% GST",
                    MailboxQuantity = "Any team size",
                    StorageCapacity = "100 GB mail + 100 GB retention/user + 1 TB/team WorkDrive",
                    SupportedDomains = "Multi-domain + white-labeling & SAML SSO",
                    SecuritySummary = "S/MIME, Mail DLP (Beta), Mobile Access Management & Vault",
                    BackupSummary = "100 GB retention/user, eDiscovery (eProtect) & WorkDrive",
                    SupportLevel = "24x7 support & enterprise suite onboarding",
                    PlanInclusionBadge = "✓ 100 GB Mail + 1 TB Team Drive",
                    Limitations = "1 TB team storage for 3–10 users (+100 GB per new user; <3 users get 100 GB/user). Includes Connect intranet.",
                    IncludedFeatures =
                    [
                        "100 GB mail + 100 GB retention/user + 1 TB/team WorkDrive",
                        "Products: Mail, Calendar, ToDo, eProtect, WorkDrive, Writer, Sheet, Show",
                        "Includes Cliq, Meeting, Vault, Directory & Connect Intranet",
                        "Email Retention, eDiscovery, S/MIME & Mail Data Loss Prevention",
                        "Trident desktop app, AI assistant (Zia) & Collaborative Office Suite"
                    ]
                }
            ],
            Faqs =
            [
                new FaqEntry { Id = "zo-1", Category = "General", Question = "What is the difference between Basic (5 GB / 10 GB) and Business / Enterprise?", Answer = "Basic (5 GB / 10 GB) focuses on custom-domain business email with IMAP/POP access, whereas Business and Enterprise bundle 30 GB+ email with Zoho WorkDrive, Writer, Sheet, Cliq and Meeting." },
                new FaqEntry { Id = "zo-2", Category = "General", Question = "Is Zoho Mail free of advertisements?", Answer = "Yes, Zoho Mail business plans are completely ad-free and do not scan email content for advertising." },
                new FaqEntry { Id = "zo-3", Category = "Features & Access", Question = "Does Zoho Mail support IMAP/POP in Outlook or Apple Mail?", Answer = "Paid Zoho Mail plans (Basic, Business, Professional and Enterprise) include IMAP and POP access for desktop and mobile mail clients, while Zoho's free plan is limited to web and mobile apps." },
                new FaqEntry { Id = "zo-4", Category = "Features & Access", Question = "Which Zoho Mail plan includes email archiving and eDiscovery?", Answer = "Professional includes 50 GB mailbox storage plus 50 GB archival/retention storage, eDiscovery and S/MIME encryption." },
                new FaqEntry { Id = "zo-5", Category = "Plans & Billing", Question = "Can we add extra mailbox storage later if a user outgrows 5 GB or 10 GB?", Answer = "Yes, storage add-ons or plan upgrades can be applied through the Zoho Admin Console." },
                new FaqEntry { Id = "zo-6", Category = "Plans & Billing", Question = "Can Zoho Mail connect with Zoho CRM and Zoho Books?", Answer = "Yes, Zoho Mail integrates natively across Zoho business apps so customer emails stay visible inside CRM records." }
            ]
        }
    ];

    private static IReadOnlyList<FaqEntry> HybridFaqs() =>
    [
        new FaqEntry { Id = "hy-1", Category = "General", Question = "What is Hybrid Email split-domain routing?", Answer = "Hybrid Email lets your organisation run Google Workspace as your primary email platform on your custom domain (such as name@yourcompany.com) while routing designated staff mailboxes to a paired secondary service like Business Email, Titan Business Email, Enterprise Email, Microsoft 365, or Zoho Mail." },
        new FaqEntry { Id = "hy-2", Category = "General", Question = "Will external clients notice two different email systems?", Answer = "No. Every employee sends and receives from the exact same @yourcompany.com domain, and internal messages between Google Workspace users and secondary mailbox users route seamlessly without bounce loops." },
        new FaqEntry { Id = "hy-3", Category = "Routing & Architecture", Question = "How do MX, SPF, DKIM and DMARC work in a hybrid setup?", Answer = "MX records point to Google Workspace as your primary mail gateway, with split-domain transport rules forwarding unmatched users to your paired secondary mail service. SPF includes both hosts, each server signs outbound mail with its own DKIM selector, and DMARC stays aligned." },
        new FaqEntry { Id = "hy-4", Category = "Routing & Architecture", Question = "Can a user on a secondary mailbox move to Google Workspace later?", Answer = "Yes. When an employee moves into a role requiring Docs, Drive, Meet or full Workspace collaboration, we migrate their mailbox history onto Google Workspace and update the routing rule cleanly." },
        new FaqEntry { Id = "hy-5", Category = "Plans & Billing", Question = "How are Google Workspace and secondary mailbox seats estimated?", Answer = "You specify the number of Google Workspace seats alongside your chosen second email service (Business Email, Titan Business Email, Enterprise Email, Microsoft 365, or Zoho Mail) in the Hybrid Email form below to view the yearly estimate for each platform." },
        new FaqEntry { Id = "hy-6", Category = "Security & Support", Question = "Does SuperEmailServers configure routing rules on both mail platforms?", Answer = "Yes. Our engineering team assists with Google Workspace routing setup, secondary host provisioning, SPF/DKIM/DMARC records and onboarding testing across both platforms." }
    ];
}
