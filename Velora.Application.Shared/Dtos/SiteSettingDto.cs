using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Velora.Application.Shared.Dtos
{
    public class SiteSettingDto
    {
        [Key]
        public Guid Id { get; set; }

        [StringLength(200)]
        public string SiteName { get; set; } = null!;

        [StringLength(300)]
        public string? DomainName { get; set; }

        [StringLength(500)]
        public string? LogoUrl { get; set; }

        [StringLength(500)]
        public string? DarkLogoUrl { get; set; }

        [StringLength(500)]
        public string? FaviconUrl { get; set; }

        [StringLength(100)]
        public string? PhoneTitle { get; set; }

        [StringLength(50)]
        public string? Phone { get; set; }

        [StringLength(100)]
        public string? Phone2Title { get; set; }

        [StringLength(50)]
        public string? Phone2 { get; set; }

        [StringLength(100)]
        public string? MobileTitle { get; set; }

        [StringLength(50)]
        public string? Mobile { get; set; }

        [StringLength(100)]
        public string? FaxTitle { get; set; }

        [StringLength(50)]
        public string? Fax { get; set; }

        [StringLength(200)]
        public string? Email { get; set; }

        [StringLength(100)]
        public string? AddressTitle { get; set; }

        [StringLength(1000)]
        public string? Address { get; set; }

        [StringLength(100)]
        public string? Address2Title { get; set; }

        [StringLength(1000)]
        public string? Address2 { get; set; }

        [StringLength(300)]
        public string? DefaultMetaTitle { get; set; }

        [StringLength(1000)]
        public string? DefaultMetaDescription { get; set; }

        [StringLength(1000)]
        public string? DefaultMetaKeywords { get; set; }
        public bool HasDuty { get; set; }

        public bool HasTax { get; set; }

        [Column(TypeName = "decimal(5, 2)")]
        public decimal? TaxPercentage { get; set; }

        [Column(TypeName = "decimal(5, 2)")]
        public decimal? DutyPercentage { get; set; }

        public bool HasCardToCardPayment { get; set; }
        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }

        public Guid? CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public Guid? UpdatedBy { get; set; }

        [StringLength(200)]
        public string? LogoAlt { get; set; }

        [StringLength(200)]
        public string? DarkLogoAlt { get; set; }

        [StringLength(200)]
        public string? SmtpHost { get; set; }

        public int? SmtpPort { get; set; }

        [StringLength(300)]
        public string? SmtpUserName { get; set; }

        [StringLength(500)]
        public string? SmtpPassword { get; set; }

        public bool? SmtpEnableSsl { get; set; }

        public int? OtpExpirationMinutes { get; set; }

        public int? OtpCodeLength { get; set; }

        public int? OtpMaxVerifyAttempts { get; set; }

        public int? OtpRequestCooldownSeconds { get; set; }

        public int? OtpMaxRequestsPerHour { get; set; }

        public bool? OtpEnabled { get; set; }
        [StringLength(500)]
        public string? Background { get; set; }
        [StringLength(500)]
        public string? BackgroundGradient { get; set; }
        public bool? HeaderPhoneEnabled { get; set; }

        [StringLength(500)]
        public string? HeaderPhone { get; set; }

        [StringLength(100)]
        public string? HeaderPhoneIcon { get; set; }

        [StringLength(50)]
        public string? HeaderPhoneColor { get; set; }
        [StringLength(500)]
        public string? HeaderBackgroundColor { get; set; }

        [StringLength(50)]
        public string? HeaderTextColor { get; set; }

        [StringLength(500)]
        public string? FooterBackgroundColor { get; set; }

        [StringLength(50)]
        public string? FooterTextColor { get; set; }

        [StringLength(50)]
        public string? TextColor { get; set; }

        [StringLength(50)]
        public string? PrimaryColor { get; set; }

        [StringLength(50)]
        public string? OnPrimaryColor { get; set; }

        [StringLength(50)]
        public string? SurfaceColor { get; set; }

        [StringLength(50)]
        public string? SurfaceTextColor { get; set; }

        [StringLength(50)]
        public string? MutedTextColor { get; set; }

        [StringLength(50)]
        public string? BorderColor { get; set; }
    }
}
