using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using System.Security.Claims;
using Velora.Application.Services;
using Velora.Application.Shared;
using Velora.Application.Shared.Attributes;
using Velora.Application.Shared.Constants;
using Velora.Application.Shared.Dtos;
using Velora.Application.Shared.Infrastructure;
using Velora.Application.Shared.Services;

namespace Velora.Host.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContentController : ControllerBase
    {
        private readonly IContentService _contentService;
        private readonly IBankAccountService _bankAccountService;
        private readonly ITransactionService _transactionService;
        private readonly IPageService _pageService;
        private readonly IContactService _contactService;
        private readonly IProductService _productService;
        private readonly IProductCategoryService _productCategoryService;
        private readonly IProductBrandService _productBrandService;
        private readonly IProductReviewService _productReviewService;
        private readonly IProductQuestionService _productQuestionService;
        private readonly IShippingMethodService _shippingMethodService;
        private readonly IShippingMethodCityService _shippingMethodCityService;
        private readonly ISiteMenuService _siteMenuService;
        private readonly IMemoryCache _memoryCache;
        private readonly ISitemapService _sitemapService;
        



        public ContentController(IContentService ContentService, IPageService pageService, IContactService contactService, IProductService productService, IProductCategoryService productCategoryService, IProductBrandService productBrandService, IProductReviewService productReviewService, IProductQuestionService productQuestionService, IBankAccountService bankAccountService, IShippingMethodService shippingMethodService, IShippingMethodCityService shippingMethodCityService, ISiteMenuService siteMenuService, IMemoryCache memoryCache, ISitemapService sitemapService)
        {

            _contentService = ContentService;
            _pageService = pageService;
            _contactService = contactService;
            _productService= productService;
            _productCategoryService= productCategoryService;
            _productBrandService= productBrandService;
            _productReviewService = productReviewService;
            _productQuestionService= productQuestionService;
            _bankAccountService= bankAccountService;
            _shippingMethodService= shippingMethodService;
            _shippingMethodCityService= shippingMethodCityService;
            _siteMenuService= siteMenuService;
            _memoryCache=memoryCache;
            _sitemapService=sitemapService;
        }


        //[HttpGet]
        //[Route("GetSiteInfo")]
        //public async Task<IActionResult> GetSiteInfo()
        //{
        //    var result = await _contentService.GetSiteInfoAsync();
        //    return Ok(result);
        //}

        [HttpGet]
        [Route("GetSiteInfoAsync")]
        public async Task<ResultDto<SiteInfoDto>> GetSiteInfoAsync()
        {
            var host = HttpContext.Request.Host.Host
                .ToLowerInvariant();

            var cacheKey = $"SiteInfo:{host}";

            //if (_memoryCache.TryGetValue(
            //    cacheKey,
            //    out ResultDto<SiteInfoDto>? cachedResult))
            //{
            //    return cachedResult!;
            //}

            try
            {
                var footerData =
                    await _pageService.GetFooterAsync();

                var siteData =
                    await _contentService.GetSiteInfoAsync();

                if (!footerData.Success ||
                    !siteData.Success ||
                    siteData.Data == null)
                {
                    return new ResultDto<SiteInfoDto>
                    {
                        Success = false,
                        Message = "Failed to load site info.",
                        Errors = new List<string>
                {
                    footerData.Message,
                    siteData.Message
                }
                    };
                }

                var bankAccounts =
                    new List<BankAccountCrud>();

                if (siteData.Data.HasCardToCardPayment)
                {
                    var bankAccountsQuery =
                        await _bankAccountService
                            .GetBankAccountsBySiteInfoId(siteData.Data.Id);

                    bankAccounts =
                        bankAccountsQuery.ToList();
                }

                // دریافت روش‌های ارسال
                var shippingMethodsQuery =
                    await _shippingMethodService.GetAllViews();

                var shippingCitiesQuery =
                    await _shippingMethodCityService.GetAllViews();

                var shippingMethods =
                    shippingMethodsQuery
                        .Where(x => x.IsActive)
                        .ToList();

                var shippingCities =
                    shippingCitiesQuery
                        .Where(x => x.IsActive)
                        .ToList();

                // تبدیل روش‌های ارسال به DTO
                var shippingMethodsDto =
                    shippingMethods
                        .Select(method => new ShippingMethodViewDto
                        {
                            Id = method.Id,
                            Name = method.Name,
                            Description = method.Description,
                            Price = method.Price.Value,
                            EstimatedDays = method.EstimatedDays.Value,
                            IsNationwide = method.IsNationwide,
                            IsDefault = method.IsDefault,

                            Cities = method.IsNationwide
                                ? new List<ShippingMethodCityViewDto>()
                                : shippingCities
                                    .Where(x => x.ParentId == method.Id)
                                    .Select(city => new ShippingMethodCityViewDto
                                    {
                                        CityId = city.CityId.Value,
                                        CityTitle = city.CityTitle,
                                        ParentId = city.ParentId
                                    })
                                    .ToList()
                        })
                        .ToList();

                // دریافت منوها
                var siteMenusQuery =
                    await _siteMenuService.GetAllViews();

                var siteMenus =
                    siteMenusQuery
                        .Where(x => x.IsActive)
                        .OrderBy(x => x.SortOrder)
                        .ToList();

                var menusDto =
                    BuildMenuTree(siteMenus, null);

                // DTO نهایی
                var result =
                    new ResultDto<SiteInfoDto>
                    {
                        Data = new SiteInfoDto
                        {
                            Footer = footerData.Data,
                            Settings = siteData.Data,
                            BankAccounts = bankAccounts,
                            Shippings = shippingMethodsDto,
                            SiteMenus = menusDto
                        },
                        Success = true
                    };

                // Cache به مدت 30 دقیقه
                //_memoryCache.Set(
                //    cacheKey,
                //    result,
                //    TimeSpan.FromMinutes(10));

                return result;
            }
            catch (Exception ex)
            {
                return new ResultDto<SiteInfoDto>
                {
                    Success = false,
                    Message = ex.Message,
                    Errors = new List<string>
            {
                ex.Message
            }
                };
            }
        }
        private List<SiteMenuViewDto> BuildMenuTree(
    List<SiteMenuCrud> menus,
    Guid? parentId)
        {
            return menus
                .Where(x => x.ParentId == parentId)
                .OrderBy(x => x.SortOrder)
                .Select(x => new SiteMenuViewDto
                {
                    Id = x.Id,

                    ParentId = x.ParentId,

                    Label = x.Link1Text,

                    Url = x.Link1Url,

                    Icon = x.Icon,

                    OpenInNewTab = x.Link1OpenInNewTab ?? false,

                    SortOrder = x.SortOrder,

                    Children = BuildMenuTree(menus, x.Id)
                })
                .ToList();
        }
        [HttpGet]
        [Route("GetPageAsync")]
        public async Task<IActionResult> GetPageAsync(string slug)
        {
            var result = await _pageService.GetPageAsync(slug);
            return Ok(result);
        }

        [HttpGet]
        [Route("GetContentDetailAsync")]
        public async Task<IActionResult> GetContentDetailAsync(string contentType,string slug)
        {
            var result = await _pageService.GetContentDetailAsync(contentType,slug);
            return Ok(result);
        }
        [HttpGet]
        [Route("GetContentPageAsync")]
        public async Task<IActionResult> GetContentPageAsync(string slug,
            int page = 1,
            int pageSize = 10,
            string? categorySlug = null,
            string? search = null,
            string? contentType = null,
            string sort = "newest")
        {
            var result = await _pageService.GetContentPageAsync(slug,page,pageSize,categorySlug,search,contentType,sort);
            return Ok(result);
        }
        [HttpPost]
        [Route("SendContactAsync")]
        public async Task<IActionResult> SendContactAsync([FromBody] ContactUsDto input)
        {
            if (!ModelState.IsValid)
            {
                return Ok(new ResultDto<ContactUsDto>
                {
                    Success = false,
                    Message = "اطلاعات ورودی معتبر نیست."
                });
            }

            var result = await _contactService.SendContactAsync(input);

            return Ok(result);
        }
        [HttpGet]
        [Route("GetProductsAsync")]
        public async Task<IActionResult> GetProductsAsync(
            int page = 1,
            int pageSize = 12,
            string? categorySlug = null,
            string? brandSlug = null,
            string? search = null,
            string sort = "newest",
            decimal? minPrice = null,
            decimal? maxPrice = null,
            Guid? discountId = null)
        {
            var result =
                await _productService.GetProductsAsync(
                    page,
                    pageSize,
                    categorySlug,
                    brandSlug,
                    search,
                    sort,
                    minPrice,
                    maxPrice,
                    discountId: discountId
                );

            return Ok(result);
        }
        [HttpGet]
        [Route("GetRelatedProductsAsync")]
        public async Task<IActionResult> GetRelatedProductsAsync(
    string? categorySlug,
    Guid? excludeProductId,
    int count = 6)
        {
            var result = await _productService.GetRelatedProductsAsync(
                categorySlug,
                count,
                excludeProductId
            );

            return Ok(result);
        }
        [HttpGet]
        [Route("GetProductDetailAsync")]
        public async Task<IActionResult> GetProductDetailAsync(
    string slug)
        {
            var result =
                await _productService
                    .GetProductDetailAsync(slug);


            return Ok(result);
        }
        [HttpGet]
        [Route("GetProductCategoryTreeAsync")]
        public async Task<IActionResult> GetProductCategoryTreeAsync()
        {
            var result =
                await _productCategoryService
                .GetProductCategoryTreeAsync();


            var data =
                result
                .Select(MapCategory)
                .ToList();


            return Ok(new ResultDto<List<ComboBoxItemDto<string>>>
            {
                Success = true,
                Data = data
            });
        }
        private ComboBoxItemDto<string> MapCategory(ProductCategoryTreeDto item)
        {
            return new ComboBoxItemDto<string>
            {
                Value = item.Slug,
                Label = item.Name,
                Code = item.Slug,

                Children = item.Children?
                    .Select(MapCategory)
                    .ToList()
                    ?? new()
            };
        }
        [HttpGet]
        [Route("GetProductBrandsAsync")]
        public async Task<IActionResult> GetProductBrandsAsync()
        {
            var result =
                await _productBrandService
                .GetProductBrandsAsync();


            var data =
                result.Data
                .Select(x => new ComboBoxItemDto<string>
                {
                    Value = x.Slug,
                    Label = x.Name,
                    Code = x.Slug
                })
                .ToList();


            return Ok(new ResultDto<List<ComboBoxItemDto<string>>>
            {
                Success = true,
                Data = data
            });
        }


        [Authorize]
        [HttpPost]
        [Route("AddProductReviewsync")]
        public async Task<IActionResult> AddProductReviewsync([FromBody] CreateProductReviewDto input)
        {
            if (input == null)
            {
                return BadRequest(
                    new ResultDto<ProductReviewDto>
                    {
                        Success = false,
                        Message = "اطلاعات نظر ارسال نشده است."
                    });
            }

            try
            {
                var result =
                    await _productReviewService.CreateUserReviewAsync(input);

                if (!result.Success)
                    return BadRequest(result);

                return Ok(new ResultDto<ProductReviewDto>
                {
                    Success = true,
                    Message = "نظر شما با موفقیت ثبت شد. پس از بررسی کارشناسان، نمایش داده خواهد شد."
                });
            }
            catch (BusinessException ex)
            {
                return BadRequest(
                    new ResultDto<ProductReviewDto>
                    {
                        Success = false,
                        Message = ex.Message
                    });
            }
        }

        [HttpGet]
        [Route("GetRatingSummaryAsync")]
        public async Task<IActionResult> GetRatingSummaryAsync(Guid productId)
        {
            var result =
                await _productReviewService
                .GetRatingSummaryAsync(productId);
            return Ok(result);
        }
        [HttpGet]
        [Route("GetUserReviewsAsync")]
        public async Task<IActionResult> GetUserReviewsAsync(Guid productId,int page = 1,int pageSize = 12)
        {
            var result =
                await _productReviewService
                .GetUserReviewsAsync(productId,page,pageSize);
            return Ok(result);
        }

        [Authorize]
        [HttpPost]
        [Route("AddProductQuestionAsync")]
        public async Task<IActionResult> AddProductQuestionAsync([FromBody] CreateProductQuestionDto input)
        {
            if (input == null)
            {
                return BadRequest(
                    new ResultDto<ProductQuestionDto>
                    {
                        Success = false,

                        Message =
                            "اطلاعات سؤال ارسال نشده است."
                    });
            }


            try
            {
                var result =
                    await _productQuestionService
                        .CreateUserQuestionAsync(input);


                if (!result.Success)
                {
                    return BadRequest(result);
                }


                return Ok(
                    new ResultDto<ProductQuestionDto>
                    {
                        Success = true,

                        Message =
                            "سؤال شما با موفقیت ثبت شد. پس از بررسی کارشناسان، نمایش داده خواهد شد."
                    });
            }
            catch (BusinessException ex)
            {
                return BadRequest(
                    new ResultDto<ProductQuestionDto>
                    {
                        Success = false,

                        Message = ex.Message
                    });
            }
        }

        [HttpGet]
        [Route("GetUserQuestionsAsync")]
        public async Task<IActionResult> GetUserQuestionsAsync(
    Guid productId,
    int page = 1,
    int pageSize = 10)
        {
            var result =
                await _productQuestionService
                    .GetUserQuestionsAsync(
                        productId,
                        page,
                        pageSize);


            return Ok(result);
        }
        [HttpGet]
        [Route("SearchProductsAsync")]
        public async Task<IActionResult> SearchProductsAsync(
    string search)
        {
            var result =
                await _productService
                    .SearchAsync(search);

            return Ok(result);
        }

        [HttpGet]
        [Route("GetSitemapUrlsAsync")]
        public async Task<IActionResult> GetSitemapUrlsAsync()
        {
            var result = await _sitemapService.GetSitemapUrlsAsync();

            return Ok(new ResultDto<List<SitemapUrlDto>>
            {
                Success = true,
                Data = result
            });
        }
    }
}
