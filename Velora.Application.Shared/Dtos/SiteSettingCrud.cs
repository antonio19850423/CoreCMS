using Microsoft.AspNetCore.Components.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Velora.Application.Shared.Attributes;
using Velora.Application.Shared.Constants;

namespace Velora.Application.Shared.Dtos
{
    public class SiteSettingCrud : BulkInsert {

        [Key]
        public Guid Id { get; set; }

        [ResourceColumn(FieldType = FieldTypes.Text, FormOrder = 1, GridOrder = 1, ShowInGrid = true, ShowInForm = true, MaxLength = 200)]
        public string SiteName { get; set; } = null!;

        [ResourceColumn(FieldType = FieldTypes.Text, FormOrder = 2, GridOrder = 2, ShowInGrid = true, ShowInForm = true, MaxLength = 200)]
        public string? DomainName { get; set; }

        [ResourceColumn(FieldType = FieldTypes.Image, FormOrder = 3, GridOrder = 3, ShowInGrid = true, ShowInForm = true, MaxLength = 500)]
        public string? LogoUrl { get; set; }

        [ResourceColumn(FieldType = FieldTypes.Text, FormOrder = 4, GridOrder = 4, ShowInGrid = true, ShowInForm = true, MaxLength = 200)]
        public string? LogoAlt { get; set; }

        [ResourceColumn(FieldType = FieldTypes.Image, FormOrder = 5, GridOrder = 5, ShowInGrid = true, ShowInForm = true, MaxLength = 500)]
        public string? DarkLogoUrl { get; set; }
        [ResourceColumn(FieldType = FieldTypes.Text, FormOrder = 6, GridOrder = 6, ShowInGrid = true, ShowInForm = true, MaxLength = 200)]
        public string? DarkLogoAlt { get; set; }

        [ResourceColumn(FieldType = FieldTypes.Image, FormOrder = 7, GridOrder = 7, ShowInGrid = true, ShowInForm = true, MaxLength = 500)]
        public string? FaviconUrl { get; set; }

        [ResourceColumn(FieldType = FieldTypes.Text, FormOrder = 8, GridOrder = 8, ShowInGrid = true, ShowInForm = true, MaxLength = 100)]
        public string? PhoneTitle { get; set; }

        [ResourceColumn(FieldType = FieldTypes.Text, FormOrder = 9, GridOrder = 9, ShowInGrid = true, ShowInForm = true, MaxLength = 50)]
        public string? Phone { get; set; }

        [ResourceColumn(FieldType = FieldTypes.Text, FormOrder = 10, GridOrder = 10, ShowInGrid = true, ShowInForm = true, MaxLength = 100)]
        public string? Phone2Title { get; set; }

        [ResourceColumn(FieldType = FieldTypes.Text, FormOrder = 11, GridOrder = 11, ShowInGrid = true, ShowInForm = true, MaxLength = 50)]
        public string? Phone2 { get; set; }

        [ResourceColumn(FieldType = FieldTypes.Text, FormOrder = 12, GridOrder = 12, ShowInGrid = true, ShowInForm = true, MaxLength = 100)]
        public string? MobileTitle { get; set; }
        [ResourceColumn(FieldType = FieldTypes.Text, FormOrder = 13, GridOrder = 13, ShowInGrid = true, ShowInForm = true, MaxLength = 50)]
        public string? Mobile { get; set; }

        [ResourceColumn(FieldType = FieldTypes.Text, FormOrder = 14, GridOrder = 14, ShowInGrid = true, ShowInForm = true, MaxLength = 100)]
        public string? FaxTitle { get; set; }

        [ResourceColumn(FieldType = FieldTypes.Text, FormOrder = 15, GridOrder = 15, ShowInGrid = true, ShowInForm = true, MaxLength = 50)]
        public string? Fax { get; set; }

        [ResourceColumn(FieldType = FieldTypes.Text, FormOrder = 16, GridOrder = 16, ShowInGrid = true, ShowInForm = true, MaxLength = 200)]
        public string? Email { get; set; }

        [ResourceColumn(FieldType = FieldTypes.Text, FormOrder = 17, GridOrder = 17, ShowInGrid = true, ShowInForm = true, MaxLength = 100)]
        public string? AddressTitle { get; set; }

        [ResourceColumn(FieldType = FieldTypes.Textarea, FormOrder = 18, GridOrder = 18, ShowInGrid = true, ShowInForm = true, MaxLength = 1000)]
        public string? Address { get; set; }

        [ResourceColumn(FieldType = FieldTypes.Text, FormOrder = 19, GridOrder = 19, ShowInGrid = true, ShowInForm = true, MaxLength = 100)]
        public string? Address2Title { get; set; }

        [ResourceColumn(FieldType = FieldTypes.Textarea, FormOrder = 20, GridOrder = 20, ShowInGrid = true, ShowInForm = true, MaxLength = 1000)]
        public string? Address2 { get; set; }

        [ResourceColumn(FieldType = FieldTypes.Text, FormOrder = 21, GridOrder = 21, ShowInGrid = true, ShowInForm = true, MaxLength = 300)]

        public string? DefaultMetaTitle { get; set; }

        [ResourceColumn(FieldType = FieldTypes.Textarea, FormOrder = 22, GridOrder = 22, ShowInGrid = true, ShowInForm = true, MaxLength = 1000)]
        public string? DefaultMetaDescription { get; set; }

        [ResourceColumn(FieldType = FieldTypes.Textarea, FormOrder = 23, GridOrder = 23, ShowInGrid = true, ShowInForm = true, MaxLength = 1000)]
        public string? DefaultMetaKeywords { get; set; }
        [ResourceColumn(FieldType = FieldTypes.Text, FormOrder = 24, GridOrder = 24, ShowInGrid = false, ShowInForm = true, MaxLength = 200)]
        public string? SmtpHost { get; set; }
        [ResourceColumn(FieldType = FieldTypes.Number, FormOrder = 25, GridOrder = 25, ShowInGrid = false, ShowInForm = true)]
        public int? SmtpPort { get; set; }

        [ResourceColumn(FieldType = FieldTypes.Text, FormOrder = 26, GridOrder = 26, ShowInGrid = false, ShowInForm = true, MaxLength = 300)]
        public string? SmtpUserName { get; set; }

        [ResourceColumn(FieldType = FieldTypes.Textarea, FormOrder = 27, GridOrder = 27, ShowInGrid = false, ShowInForm = true, MaxLength = 500)]
        public string? SmtpPassword { get; set; }
        [ResourceColumn(FieldType = FieldTypes.Checkbox, FormOrder = 28, GridOrder = 28, ShowInGrid = false, ShowInForm = true)]
        public bool? SmtpEnableSsl { get; set; }
        [ResourceColumn(FieldType = FieldTypes.Number, FormOrder = 29, GridOrder = 29, ShowInGrid = false, ShowInForm = true)]
        public int? OtpExpirationMinutes { get; set; }
        [ResourceColumn(FieldType = FieldTypes.Number, FormOrder = 30, GridOrder = 30, ShowInGrid = false, ShowInForm = true)]
        public int? OtpCodeLength { get; set; }
        [ResourceColumn(FieldType = FieldTypes.Number, FormOrder = 31, GridOrder = 31, ShowInGrid = false, ShowInForm = true)]
        public int? OtpMaxVerifyAttempts { get; set; }
        [ResourceColumn(FieldType = FieldTypes.Number, FormOrder = 32, GridOrder = 32, ShowInGrid = false, ShowInForm = true)]
        public int? OtpRequestCooldownSeconds { get; set; }
        [ResourceColumn(FieldType = FieldTypes.Number, FormOrder = 33, GridOrder = 33, ShowInGrid = false, ShowInForm = true)]
        public int? OtpMaxRequestsPerHour { get; set; }
        [ResourceColumn(FieldType = FieldTypes.Checkbox, FormOrder = 34, GridOrder = 34, ShowInGrid = false, ShowInForm = true)]
        public bool HasDuty { get; set; }
        [ResourceColumn(FieldType = FieldTypes.Checkbox, FormOrder = 35, GridOrder = 35, ShowInGrid = false, ShowInForm = true)]
        public bool HasTax { get; set; }

        [ResourceColumn(FieldType = FieldTypes.Number, FormOrder = 36, GridOrder = 36, ShowInGrid = false, ShowInForm = true)]
        public decimal? TaxPercentage { get; set; }

        [ResourceColumn(FieldType = FieldTypes.Number, FormOrder = 37, GridOrder = 37, ShowInGrid = false, ShowInForm = true)]
        public decimal? DutyPercentage { get; set; }
        [ResourceColumn(FieldType = FieldTypes.Checkbox, FormOrder = 38, GridOrder = 38, ShowInGrid = false, ShowInForm = true)]
        public bool HasCardToCardPayment { get; set; }
        [ResourceColumn(FieldType = FieldTypes.Checkbox, FormOrder = 39, GridOrder = 39, ShowInGrid = true, ShowInForm = true)]
        public bool IsActive { get; set; }

        [ResourceColumn(FieldType = FieldTypes.Text, FormOrder = 40, GridOrder = 40, ShowInGrid = true, ShowInForm = false)]
        public string CreatedAtPersian { get; set; }
        [ResourceColumn(FieldType = FieldTypes.Text, FormOrder = 41, GridOrder = 41, ShowInGrid = true, ShowInForm = false)]
        public string UpdatedAtPersian { get; set; }
        [ResourceColumn(FieldType = FieldTypes.Date, FormOrder = 42, GridOrder = 42, ShowInGrid = true, ShowInForm = false)]
        public string? CreatedByName { get; set; }
        [ResourceColumn(FieldType = FieldTypes.Date, FormOrder = 43, GridOrder = 43, ShowInGrid = true, ShowInForm = false)]
        public string? UpdatedByName { get; set; }
        [ResourceColumn(FieldType = FieldTypes.Textarea, FormOrder = 44, GridOrder = 44, ShowInGrid = false, ShowInForm = true)]
        public string? Background { get; set; }
        [ResourceColumn(FieldType = FieldTypes.Textarea, FormOrder = 45, GridOrder = 45, ShowInGrid = false, ShowInForm = true)]
        public string? BackgroundGradient { get; set; }
        [ResourceColumn(FieldType = FieldTypes.Checkbox, FormOrder = 46, GridOrder = 46, ShowInGrid = false, ShowInForm = true)]
        public bool? HeaderPhoneEnabled { get; set; }

        [ResourceColumn(FieldType = FieldTypes.Text, FormOrder = 47, GridOrder = 47, ShowInGrid = false, ShowInForm = true,MaxLength =500)]
        public string? HeaderPhone { get; set; }

        [ResourceColumn(FieldType = FieldTypes.Text, FormOrder = 48, GridOrder = 48, ShowInGrid = false, ShowInForm = true, MaxLength = 100)]
        public string? HeaderPhoneIcon { get; set; }

        [ResourceColumn(FieldType = FieldTypes.Text, FormOrder = 49, GridOrder = 49, ShowInGrid = false, ShowInForm = true, MaxLength = 50)]
        public string? HeaderPhoneColor { get; set; }
        [ResourceColumn(FieldType = FieldTypes.Text, FormOrder = 50, GridOrder = 50, ShowInGrid = false, ShowInForm = true, MaxLength = 50)]

        public string? HeaderBackgroundColor { get; set; }

        [ResourceColumn(FieldType = FieldTypes.Text, FormOrder = 51, GridOrder = 51, ShowInGrid = false, ShowInForm = true, MaxLength = 50)]

        public string? HeaderTextColor { get; set; }

        [ResourceColumn(FieldType = FieldTypes.Text, FormOrder = 52, GridOrder = 52, ShowInGrid = false, ShowInForm = true, MaxLength = 50)]

        public string? FooterBackgroundColor { get; set; }

        [ResourceColumn(FieldType = FieldTypes.Text, FormOrder = 53, GridOrder = 53, ShowInGrid = false, ShowInForm = true, MaxLength = 50)]

        public string? FooterTextColor { get; set; }

        [ResourceColumn(FieldType = FieldTypes.Text, FormOrder = 54, GridOrder = 54, ShowInGrid = false, ShowInForm = true, MaxLength = 50)]

        public string? TextColor { get; set; }

        [ResourceColumn(FieldType = FieldTypes.Text, FormOrder = 54, GridOrder = 54, ShowInGrid = false, ShowInForm = true, MaxLength = 50)]

        public string? PrimaryColor { get; set; }

        [ResourceColumn(FieldType = FieldTypes.Text, FormOrder = 55, GridOrder = 55, ShowInGrid = false, ShowInForm = true, MaxLength = 50)]

        public string? OnPrimaryColor { get; set; }

        [ResourceColumn(FieldType = FieldTypes.Text, FormOrder = 56, GridOrder = 56, ShowInGrid = false, ShowInForm = true, MaxLength = 50)]

        public string? SurfaceColor { get; set; }

        [ResourceColumn(FieldType = FieldTypes.Text, FormOrder = 57, GridOrder = 57, ShowInGrid = false, ShowInForm = true, MaxLength = 50)]

        public string? SurfaceTextColor { get; set; }

        [ResourceColumn(FieldType = FieldTypes.Text, FormOrder = 58, GridOrder = 58, ShowInGrid = false, ShowInForm = true, MaxLength = 50)]

        public string? MutedTextColor { get; set; }
        [ResourceColumn(FieldType = FieldTypes.Text, FormOrder = 59, GridOrder = 59, ShowInGrid = false, ShowInForm = true, MaxLength = 50)]

        public string? BorderColor { get; set; }

    }
}
