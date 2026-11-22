using AutoMapper;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Velora.Application.Shared.Constants;
using Velora.Application.Shared.Dtos;
using Velora.Application.Shared.Enums;
using Velora.Application.Shared.Extensions;
using Velora.Application.Shared.Repositories;
using Velora.Application.Shared.Services;
using Velora.Infrastructure.ORM.Interfaces.MyApp.Orm.Interfaces;

namespace Velora.Application.Services
{
    public class ResourceService : GenericService<SqlResource, PgResource, ResourceDto>, IResourceService
    {
        private readonly ISqlRepository<PgResource> _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IResourceTypeService _resourceTypeService;
        private readonly ITransactionService _transactionService;
        private readonly IModelValidationService _modelValidationService;
        private readonly Lazy<IExcelTemplateService> _excelTemplateService;
        private readonly Lazy<IPermissionService> _permissionService;
        protected readonly Lazy<ILocalizationMessageService> _messageService;
        private readonly IConfiguration _configuration;
        public ResourceService(ISqlRepository<SqlResource> sqlRepository, IPosgreSqlRepository<PgResource> pgRepository, IMapper mapper, IConfiguration configuration, IResourceTypeService resourceTypeService, IGeneralSettingService generalSettingService, Lazy<ILocalizationMessageService> messageService, ITransactionService transactionService, IModelValidationService modelValidationService, Lazy<IExcelTemplateService> excelTemplateService, ICurrentUserService currentUserService, Lazy<IPermissionService> permissionService) : base(sqlRepository, pgRepository, mapper, configuration, messageService, currentUserService)
        {
            _mapper = mapper;
            _resourceTypeService = resourceTypeService;
            _messageService = messageService;
            _transactionService = transactionService;
            _modelValidationService = modelValidationService;
            _excelTemplateService = excelTemplateService;
            _permissionService = permissionService;
            _configuration = configuration;
        }

        public async Task<IQueryable<ResourcesViewDto>> GetAllViews()
        {
            return await GetAllViewQueryable<PgResourcesView, SqlResourcesView, ResourcesViewDto>();
        }

        public async Task<List<ResourcesViewDto>> GetAllMenusAsync(string languageCode)
        {
            const string resourceTypeCode = "MENU";

            var resourceType = _dbType == DatabaseType.SqlServer
                ? await _resourceTypeService.FirstOrDefaultAsync<SqlResourceType>(
                    x => x.Code.ToLower() == resourceTypeCode.ToLower())
                : await _resourceTypeService.FirstOrDefaultAsync<PgResourcetype>(
                    x => x.Code.ToLower() == resourceTypeCode.ToLower());

            if (resourceType.Data == null)
                return new List<ResourcesViewDto>();

            // دریافت کد منابع مجاز برای نقش‌های کاربر
            var allowedResourceCodes =
                await _permissionService.Value.GetAllowedMenuResourceIdsAsync();

            var roleCodes = _currentUserService.GetRoleCodes();

            // دریافت منوهای فعال
            var resourcesQuery =
                await GetAllViewQueryable<PgResourcesView, SqlResourcesView, ResourcesViewDto>();

            var allMenus = resourcesQuery
      .Where(r =>
          r.ResourceTypeId == resourceType.Data.Id &&
          r.LanguageCode == languageCode &&
          r.IsActive == true)
      .ToList()
      .GroupBy(r => r.ResourceId)
      .Select(g => g.First())
      .OrderBy(r => r.Order)
      .ToList();

            var lookup = allMenus.ToLookup(m => m.ParentId);

            List<ResourcesViewDto> BuildTree(Guid? parentId)
            {
                var result = new List<ResourcesViewDto>();

                foreach (var menu in lookup[parentId].OrderBy(m => m.Order))
                {
                    var children = BuildTree(menu.ResourceId);
                    if (menu.ResourceCode == "REPORTS" && children.Count == 0)
                        continue;
                    var isAllowed = allowedResourceCodes.Contains(menu.ResourceCode);

                    var shouldDisplay = ShouldDisplayMenu(
                        menu.ResourceCode,
                        roleCodes
                    );

                    if ((!isAllowed || !shouldDisplay) && children.Count == 0)
                        continue;

                    menu.Children = children;

                    result.Add(menu);
                }

                return result;
            }

            return BuildTree(null);
        }
        public async Task<ResultDto<ResourceDto>> CreateAsync(ResourceCrud input)
        {
            var (successMessage, errorMessage) = await _messageService.Value.GetSaveMessagesAsync();
            try
            {
                var validation = await _modelValidationService.ValidateAsync(input);
                if (!validation.Success)
                    return new ResultDto<ResourceDto>
                    {
                        Success = false,
                        Message = await _messageService.Value.GetMessageAsync(LocalizationKeys.ValidationFailed, "Form has errors. Please fix them."),
                        Errors = validation.Data
                    };
                var resource = _mapper.Map<ResourceDto>(input);
                var result = await CreateAsync(resource);
                if (!result.Success)
                    return result;
                await _transactionService.CommitAsync();
                return result;
            }
            catch (Exception ex)
            {
                await _transactionService.RollbackAsync();
                var result = new ResultDto<ResourceDto>
                {
                    Success = false,
                    Message = errorMessage,
                };
                result.Errors.Add(ex.Message);
                return result;
            }
        }

        public async Task<ResultDto<ResourceCrud>> CreateAdvancedAsync(ResourceCrud input)
        {
            var (successMessage, errorMessage) = await _messageService.Value.GetSaveMessagesAsync();
            try
            {
                var resource = _mapper.Map<ResourceDto>(input);
                var result = await CreateWithViewAsync(resource, GetResourceById, x => x.Id);
                if (result.Success)
                    result.Message = successMessage;
                return result;
            }
            catch (Exception ex)
            {
                await _transactionService.RollbackAsync();
                var result = new ResultDto<ResourceCrud>
                {
                    Success = false,
                    Message = errorMessage
                };
                result.Errors.Add(ex.Message);
                return result;
            }
        }

        public async Task<ResultDto<ResourceCrud>> UpdateAsync(ResourceCrud input)
        {
            var (successMessage, errorMessage) = await _messageService.Value.GetSaveMessagesAsync();
            try
            {
                if (input.Id == null)
                {
                    return new ResultDto<ResourceCrud>
                    {
                        Success = false,
                        Message = await _messageService.Value.GetMessageAsync(LocalizationKeys.IdRequired)
                    };
                }

                var validation = await _modelValidationService.ValidateAsync(input);
                if (!validation.Success)
                    return new ResultDto<ResourceCrud>
                    {
                        Success = false,
                        Message = await _messageService.Value.GetMessageAsync(LocalizationKeys.ValidationFailed, "Form has errors. Please fix them."),
                        Errors = validation.Data
                    };
                var resource = _mapper.Map<ResourceDto>(input);
                var userResult = await UpdateAsync(resource, input.Id.Value);
                if (!userResult.Success)
                {
                    return new ResultDto<ResourceCrud>
                    {
                        Success = false,
                        Message = userResult.Message,
                        Errors = userResult.Errors
                    };
                }

                await _transactionService.CommitAsync();
                var viewResult = await GetResourceById(input.Id.Value);
                if (viewResult == null)
                {
                    return new ResultDto<ResourceCrud>
                    {
                        Success = false,
                        Message = "اطلاعات پس از ویرایش قابل دریافت نیست."
                    };
                }

                return new ResultDto<ResourceCrud>
                {
                    Success = true,
                    Message = successMessage,
                    Data = viewResult
                };
            }
            catch (Exception ex)
            {
                await _transactionService.RollbackAsync();
                var result = new ResultDto<ResourceCrud>
                {
                    Success = false,
                    Message = errorMessage,
                };
                result.Errors.Add(ex.Message);
                return result;
            }
        }

        public async Task<byte[]> ExportAsync(bool exportCurrentPage, int pageNumber, int pageSize)
        {
            // 1️⃣ گرفتن همه داده‌ها از query
            var query = await GetAllViews(); // IQueryable<Resource>
            // 2️⃣ Paging و Mapping به DTO
            List<ResourcesViewDto> data;
            if (exportCurrentPage)
            {
                data = query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();
            }
            else
            {
                data = query.ToList();
            }

            var resource = _mapper.Map<List<ResourceCrud>>(data);
            // 3️⃣ تولید Template اکسل با Lookup (مثلاً 5 ردیف خالی اضافه)
            var templateBytes = await _excelTemplateService.Value.GenerateTemplateWithLookupsAsync(LookupEntities.Resource, // نام مدل DTO
 data.Count + 5);
            // 4️⃣ پر کردن داده‌ها در Template با Extension Method
            var resultBytes = templateBytes.FillDataIntoTemplate(data, startRow: 3);
            return resultBytes;
        }

        public async Task<ResourceDto?> GetByCodeAsync(string code)
        {
            var repo = GetRepository(); // متد protected در GenericService
            if (_dbType == DatabaseType.SqlServer)
            {
                var entity = await repo.FirstOrDefaultAsync((Expression<Func<SqlResource, bool>>)(x => x.Code.ToUpper() == code.ToUpper()));
                return _mapper.Map<ResourceDto>(entity);
            }
            else
            {
                var entity = await repo.FirstOrDefaultAsync((Expression<Func<PgResource, bool>>)(x => x.Code.ToUpper() == code.ToUpper()));
                return _mapper.Map<ResourceDto>(entity);
            }
        }

        public async Task<ResourceCrud?> GetResourceById(Guid id)
        {
            return await GetSqlViewByIdQueryable<SqlResourcesView, ResourceCrud>(id);
        }
        private string GetSiteType()
        {
            return _configuration["Seed:CmsConfiguration:Type"]?
                .Trim()
                .ToLowerInvariant() ?? "simple";
        }

        private bool ShouldDisplayMenu(
            string resourceCode,
            List<string> roleCodes)
        {
            var code = resourceCode.Trim().ToUpperInvariant();

            var roles = roleCodes
                .Select(x => x.Trim().ToUpperInvariant())
                .ToHashSet();

            var isDev = roles.Contains("DEV");
            var isAdmin = roles.Contains("ADMIN");
            var isShop = GetSiteType() == "shop";

            // منوهایی که نباید مستقل نمایش داده شوند
            if (HiddenStandaloneMenus.Contains(code))
                return false;

            // منوهای مخصوص توسعه‌دهنده
            if (DevOnlyMenus.Contains(code))
                return isDev;

            // منوهای فروشگاهی مشترک بین DEV و ADMIN
            if (ShopMenus.Contains(code))
                return isShop && (isDev || isAdmin);

            return true;
        }



        private static readonly HashSet<string> DevOnlyMenus = new()
{
    "ROLE_MANAGEMENT",
    "RESOURCETYPE_MANAGEMENT",
    "SMSLOG_MANAGEMENT_MENU",
    "SMSSETTING_MANAGEMENT_MENU",
    "RESOURCE_MANAGEMENT_MENU",
    "PERMISSION_MANAGEMENT_MENU",
    "CMSCONFIGURATION_MANAGEMENT_MENU",
    "PAYMENTGATEWAY_MANAGEMENT_MENU"
};

        private static readonly HashSet<string> ShopMenus = new()
{
    "PRODUCTTAG_MANAGEMENT_MENU",
    "PRODUCTCATEGORY_MANAGEMENT_MENU",
    "PRODUCTBRAND_MANAGEMENT_MENU",
    "PRODUCTATTRIBUTE_MANAGEMENT_MENU",
    "CATEGORYATTRIBUTE_MANAGEMENT_MENU",
    "PRODUCTTYPE_MANAGEMENT_MENU",
    "INVENTORYTRANSACTIONREASON_MANAGEMENT_MENU",

    "PRODUCT_MANAGEMENT_MENU",
    "COUPON_MANAGEMENT_MENU",
    "DISCOUNT_MANAGEMENT_MENU",
    "NEWSLETTERSUBSCRIBER_MANAGEMENT",

    "PRODUCTQUESTION_MANAGEMENT_MENU",
    "PAYMENT_MANAGEMENT_MENU",
    "ORDERMANAGEMENT_MANAGEMENT_MENU",
    "INVENTORYMANAGEMENT_MANAGEMENT_MENU",
    "PRODUCTSALESMANAGEMENT_MANAGEMENT_MENU",
    "CUSTOMERMANAGEMENT_MANAGEMENT_MENU",
    "INVENTORYTRANSACTION_MANAGEMENT_MENU",
"PRODUCTREVIEW_MANAGEMENT_MENU",
"SHIPPINGMETHOD_MANAGEMENT_MENU",
"PRODUCTINVENTORYTRANSACTION_MANAGEMENT_MENU",
"USER_MANAGEMENT_MENU"
};

        private static readonly HashSet<string> HiddenStandaloneMenus = new()
{
    "SECTIONITEM_MANAGEMENT_MENU",
    "SECTION_MANAGEMENT_MENU",
    "CONTENTITEM_MANAGEMENT_MENU",
    "PRODUCTFILE_MANAGEMENT_MENU",
    "DISCOUNTITEM_MANAGEMENT_MENU",
    "PRODUCTVARIANT_MANAGEMENT_MENU",
    "COUPONUSAGE_MANAGEMENT_MENU",
    "PAYMENTSTATUSLOG_MANAGEMENT_MENU",
    "SHIPPINGMETHODCITY_MANAGEMENT_MENU",
    "SHOPPINGCARTITEM_MANAGEMENT_MENU",
    "BANKACCOUNT_MANAGEMENT_MENU",
    "PRODUCTATTRIBUTEVALUE_MANAGEMENT_MENU",
    "TEMPLATECOMPONENT_MANAGEMENT_MENU",
       "COMPONENT_TYPE_MANAGEMENT_MENU",
    "TEMPLATE_MANAGEMENT_MENU"
};

    }
}