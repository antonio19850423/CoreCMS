using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Velora.Application.Shared.Enums;
using Velora.EntityFrameworkCore.EntityFramework.SqlServer;

namespace Velora.Application.Shared.Constants
{
    public static class LocalizationKeysExtensions
    {
        /// <summary>
        /// تبدیل enum به کلید localization با prefix دلخواه
        /// </summary>
        public static string ToKey(this LocalizationKeys key, string prefix)
        {
            return $"{prefix}{key}";
        }

        /// <summary>
        /// تبدیل enum به کلید localization با پیش‌فرض "Message."
        /// </summary>
        public static string ToMessageKey(this LocalizationKeys key)
        {
            return key.ToKey("Message.");
        }
    }
    public static class FieldTypes
    {
        public const string Text = "Text";
        public const string Number = "Number";
        public const string Date = "Date";
        public const string Checkbox = "Checkbox";
        public const string Select = "Select";
        public const string Autocomplete = "Autocomplete";
        public const string Textarea = "Textarea";
        public const string SelectBox = "SelectBox";
        public const string ComboBox = "ComboBox";
        public const string Image = "Image";
        public const string MultiSelectBox = "MultiSelectBox";
        public const string Link = "Link";
        public const string HiddenText = "HiddenText";
        public const string Lable = "Lable";
        public const string Currency = "Currency";
        public const string TextEditor = "TextEditor";


        // هر نوع کنترل دیگری که نیاز دارید
    }
    public static class InputMasks
    {
        public const string None = "None";
        public const string Email = "Email";
        public const string Phone = "Phone";
        public const string Mobile = "Mobile";
        public const string NationalCode = "NationalCode";
        public const string Currency = "Currency";
        public const string Number = "Number";
        public const string Password = "Password";
        
        }
    public static class LookupEntities
    {
        public const string ResourceType = "ResourceType";
        public const string Resource = "Resource";
        public const string User = "User";
        public const string Role = "Role";
        public const string Permission = "Permission";
        public const string ComponentType = "ComponentType";
        public const string Category = "Category";
        public const string PageTemplate = "PageTemplate";
        public const string PageTemplateComponent = "PageTemplateComponent";
        public const string Page = "Page";
        public const string Section = "Section";
        public const string CmsConfiguration = "CmsConfiguration";
        public const string SiteSetting = "SiteSetting";
        public const string SectionItem = "SectionItem";
        public const string SectionGroupItem = "SectionGroupItem";
        public const string ContentItem = "ContentItem";
        public const string LinkType = "LinkType";
        public const string SiteMenu = "SiteMenu";
        public const string ContentCategory = "ContentCategory";
        public const string Tag = "Tag";
        public const string ProductTag = "ProductTag";
        public const string ProductCategory = "ProductCategory";
        public const string ProductBrand = "ProductBrand";
        public const string ProductAttribute = "ProductAttribute";
        public const string CategoryAttribute = "CategoryAttribute";
        public const string ProductType = "ProductType";
        public const string InventoryTransactionReason = "InventoryTransactionReason";
        public const string Product = "Product";
        public const string ProductFile = "ProductFile";
        public const string ProductAttributeValue = "ProductAttributeValue";
        public const string ProductVariant = "ProductVariant";
        public const string ProductInventoryTransaction = "ProductInventoryTransaction";
        public const string Discount = "Discount";
        public const string DiscountItem = "DiscountItem";
        public const string Coupon = "Coupon";
        public const string SmsSetting = "SmsSetting";
        public const string SmsLog = "SmsLog";
        public const string UserOtp = "UserOtp";
        public const string UserAddress = "UserAddress";
        public const string City = "City";
        public const string State = "State";
        public const string ProductReview = "ProductReview";
        public const string ProductQuestion = "ProductQuestion";
        public const string PaymentGateway = "PaymentGateway";
        public const string ShippingMethod = "ShippingMethod";
        public const string ShippingMethodCity = "ShippingMethodCity";
        public const string BankAccount = "BankAccount";
        public const string CouponUsage = "CouponUsage";
        public const string ShoppingCart = "ShoppingCart";
        public const string ShoppingCartItem = "ShoppingCartItem";
        public const string PaymentStatus = "PaymentStatus";
        public const string Payment = "Payment";
        public const string PaymentStatusLog = "PaymentStatusLog";
        public const string ProductSalesManagement = "ProductSalesManagement";
        public const string OrderManagement = "OrderManagement";
        public const string InventoryManagement = "InventoryManagement";
        public const string CustomerManagement = "CustomerManagement";
        public const string NewsletterSubscriber = "NewsletterSubscriber";
        public const string ContentType = "ContentType";


        // سایر entityها...
    }
    public static class AppRoles
    {
        public const string Admin = "Admin";
        public const string Developer = "Developer";
    }


    public static class SeederNames
    {
        public const string Core = "Seed_Core_Data";
        public const string Localization = "Seed_Localization";
        public const string Resources = "Seed_Resources";
        public const string Permissions = "Seed_Permissions";
        public const string Settings = "Seed_Settings";
    }
    public static class SiteTypes
    {
        public const string COMPANY = "COMPANY";
    }


    public static class SmsTemplateNames
    {
        public const string AUTHOTP = "AUTHOTP";
    }
    public static class RoleCodes
    {
        public const string USER = "USER";
        public const string DEV = "DEV";
        public const string ADMIN = "ADMIN";
    }
    public static class ProductTypes
    {
        public const string Simple = "Simple";
        public const string Physical = "Physical";
        public const string Download = "Download";
    }
}
