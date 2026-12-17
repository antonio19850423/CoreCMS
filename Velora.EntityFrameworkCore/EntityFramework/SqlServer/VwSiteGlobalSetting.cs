using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Velora.EntityFrameworkCore.EntityFramework.SqlServer;

[Keyless]
public partial class VwSiteGlobalSetting
{
    public Guid Id { get; set; }

    [StringLength(200)]
    public string SiteName { get; set; } = null!;

    [StringLength(300)]
    public string? DomainName { get; set; }

    [StringLength(500)]
    public string? LogoUrl { get; set; }

    [StringLength(200)]
    public string? LogoAlt { get; set; }

    [StringLength(500)]
    public string? DarkLogoUrl { get; set; }

    [StringLength(200)]
    public string? DarkLogoAlt { get; set; }

    [StringLength(500)]
    public string? FaviconUrl { get; set; }

    [StringLength(50)]
    public string? Phone { get; set; }

    [StringLength(50)]
    public string? Phone2 { get; set; }

    [StringLength(50)]
    public string? Mobile { get; set; }

    [StringLength(50)]
    public string? Fax { get; set; }

    [StringLength(200)]
    public string? Email { get; set; }

    [StringLength(1000)]
    public string? Address { get; set; }

    [StringLength(1000)]
    public string? Address2 { get; set; }

    [StringLength(300)]
    public string? DefaultMetaTitle { get; set; }

    [StringLength(1000)]
    public string? DefaultMetaDescription { get; set; }

    [StringLength(1000)]
    public string? DefaultMetaKeywords { get; set; }

    public bool EnableBlog { get; set; }

    public bool EnableShop { get; set; }

    public bool EnableSeo { get; set; }

    public bool EnableCache { get; set; }

    public bool EnableComments { get; set; }

    public bool EnableMultiLanguage { get; set; }

    public bool EnableNews { get; set; }

    [StringLength(50)]
    public string SiteType { get; set; } = null!;

    [StringLength(100)]
    public string? DefaultTheme { get; set; }

    public bool HasTax { get; set; }

    [Column(TypeName = "decimal(5, 2)")]
    public decimal? TaxPercentage { get; set; }

    public bool HasDuty { get; set; }

    [Column(TypeName = "decimal(5, 2)")]
    public decimal? DutyPercentage { get; set; }

    public bool HasCardToCardPayment { get; set; }

    public bool? EnableFaq { get; set; }

    public bool? EnablePrivacy { get; set; }

    public bool? EnableProductBrandsMenu { get; set; }

    public bool? EnableProductCategoriesMenu { get; set; }

    public bool? EnableProductSearchMenu { get; set; }

    public bool? EnableDynamicPages { get; set; }

    public bool? EnableUserLogin { get; set; }

    public bool? EnableUserRegistration { get; set; }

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
