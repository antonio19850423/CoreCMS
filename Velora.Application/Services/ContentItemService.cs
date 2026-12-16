using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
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
using Velora.Application.Shared.Infrastructure;
using Velora.Application.Shared.Repositories;
using Velora.Application.Shared.Services;
using Velora.EntityFrameworkCore.EntityFramework.SqlServer;
using Velora.Infrastructure.ORM.Interfaces.MyApp.Orm.Interfaces;

namespace Velora.Application.Services
{
    public class ContentItemService : GenericService<SqlContentItem, SqlContentItem, ContentItemDto>, IContentItemService
    {
        private readonly ISqlRepository<SqlContentItem> _sqlrepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ITransactionService _transactionService;
        private readonly IModelValidationService _modelValidationService;
        protected readonly Lazy<ILocalizationMessageService> _messageService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _config;
        private readonly Lazy<IExcelTemplateService> _excelTemplateService;
        private readonly IContentItemService _roleContentItemService;
        protected readonly ICurrentUserService _currentUserService;
        protected readonly IContentItemTagService _contentItemTagService;
        protected readonly Lazy<IPageService> _pageService;
        public ContentItemService(ISqlRepository<SqlContentItem> sqlRepository, IPosgreSqlRepository<SqlContentItem> pgRepository, IMapper mapper, IConfiguration configuration, ITransactionService transactionService, IWebHostEnvironment env, Lazy<ILocalizationMessageService> messageService, IModelValidationService modelValidationService, IConfiguration config, Lazy<IExcelTemplateService> excelTemplateService, ICurrentUserService currentUserService, IContentItemTagService contentItemTagService, Lazy<IPageService> pageService) : base(sqlRepository, pgRepository, mapper, configuration, messageService, currentUserService)
        {
            _mapper = mapper;
            _transactionService = transactionService;
            _messageService = messageService;
            _modelValidationService = modelValidationService;
            _env = env;
            _config = config;
            _excelTemplateService = excelTemplateService;
            _currentUserService = currentUserService;
            _contentItemTagService = contentItemTagService;
            _pageService = pageService;
        }

        public async Task<IQueryable<ContentItemCrud>> GetAllViews()
        {
            return await GetAllViewQueryable<SqlContentItemView, SqlContentItemView, ContentItemCrud>();
        }

        public async Task<ResultDto<ContentItemDto>> CreateAsync(ContentItemCrud input)
        {
            var(successMessage, errorMessage) = await _messageService.Value.GetSaveMessagesAsync();
            try
            {
                var validation = await _modelValidationService.ValidateAsync(input);
                if (!validation.Success)
                    return new ResultDto<ContentItemDto>
                    {
                        Success = false,
                        Message = await _messageService.Value.GetMessageAsync(LocalizationKeys.ValidationFailed, "Form has errors. Please fix them."),
                        Errors = validation.Data
                    };
                var ContentItem = new ContentItemDto
                {
                    Title = input.Title,
                    Content = input.Content,
                    Summary = input.Summary,
                    PublishedAt = input.PublishedAt,
                    PageId = input.ParentId,
                    ImageUrl = input.ImageUrl,
                    ImageAlt = input.ImageAlt,
                    ExternalUrl = input.ExternalUrl,
                    AuthorAvatarUrl = input.AuthorAvatarUrl,
                    AuthorName = input.AuthorName,
                    AuthorTitle = input.AuthorTitle,
                    CategoryId = input.CategoryId,
                    ContentType = input.ContentType,
                    IsActive = input.IsActive,
                    SortOrder = input.SortOrder,
                    Slug = input.Slug,
                    SourceTitle = input.SourceTitle,
                    SourceUrl = input.SourceUrl,
                    ImageDetailAlt = input.ImageDetailAlt,
                    ImageDetailUrl = input.ImageDetailUrl,
                    IsPublished = input.IsPublished,
                    MetaDescription = input.MetaDescription,
                    MetaKeywords = input.MetaKeywords,
                    MetaTitle= input.MetaTitle,

                };
                var ContentItemResult = await CreateAsync(ContentItem);
                if (!ContentItemResult.Success)
                    return ContentItemResult;
                var ContentItemId = ContentItemResult.Data.Id;
                var TagIds = input.TagIds?.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(Guid.Parse).ToList();
                var ContentItemTags = await _contentItemTagService.GetByContentItemTagsAsync(ContentItemId);
                var tagsToRemove = ContentItemTags.Where(r => !TagIds.Contains(r.TagId)).ToList();
                foreach (var r in tagsToRemove)
                {
                    await _contentItemTagService.DeleteAsync(r.Id);
                }

                if (TagIds.Any())
                {
                    foreach (var Tag in TagIds)
                    {
                        var ContentItemTag = new ContentItemTagDto
                        {
                            TagId = Tag,
                            ContentItemId = ContentItemId
                        };
                        await _contentItemTagService.CreateAsync(ContentItemTag);
                    }
                }

                await _transactionService.CommitAsync();
                return ContentItemResult;
            }
            catch (Exception ex)
            {
                await _transactionService.RollbackAsync();
                var result = new ResultDto<ContentItemDto>
                {
                    Success = false,
                    Message = errorMessage,
                };
                result.Errors.Add(ex.Message);
                return result;
            }
        }

        public async Task<ResultDto<ContentItemCrud>> CreateAdvancedAsync(ContentItemCrud input)
        {
            var(successMessage, errorMessage) = await _messageService.Value.GetSaveMessagesAsync();
            try
            {
                var validation = await _modelValidationService.ValidateAsync(input);
                if (!validation.Success)
                    return new ResultDto<ContentItemCrud>
                    {
                        Success = false,
                        Message = await _messageService.Value.GetMessageAsync(LocalizationKeys.ValidationFailed, "Form has errors. Please fix them."),
                        Errors = validation.Data
                    };
                var errors = await QueryValidationHelper.ValidateUniquenessAsync(
                      await GetAllQuery(),
                      input.Id,
                      (
                          x => x.Slug != null &&
     input.Slug != null &&
     x.Slug.ToLower() == input.Slug.ToLower() && x.ContentType == input.ContentType,
                          "این اسلاگ قبلاً ثبت شده است"
                      )
                  );
                if (errors.Any())
                {
                    return new ResultDto<ContentItemCrud>
                    {
                        Success = false,
                        Message = "اطلاعات آیتم‌ها تکراری است",
                        Errors = errors
                    };
                }
                await SetContentTypeAsync(input);
                input.Content = Velora.Application.Shared.Infrastructure.ConvertHtml.ConvertH1ToH2(input.Content);
                var contentItem = new ContentItemDto
                {
                    Title = input.Title,
                    Content = input.Content,
                    Summary = input.Summary,
                    PublishedAt = input.PublishedAt,
                    PageId = input.ParentId,
                    ImageUrl = input.ImageUrl,
                    ImageAlt = input.ImageAlt,
                    ExternalUrl = input.ExternalUrl,
                    AuthorAvatarUrl = input.AuthorAvatarUrl,
                    AuthorName = input.AuthorName,
                    AuthorTitle = input.AuthorTitle,
                    CategoryId = input.CategoryId,
                    ContentType = input.ContentType,
                    IsActive = input.IsActive,
                    SortOrder = input.SortOrder,
                    Slug = input.Slug,
                    SourceTitle = input.SourceTitle,
                    SourceUrl = input.SourceUrl,
                    ImageDetailAlt = input.ImageDetailAlt,
                    ImageDetailUrl = input.ImageDetailUrl,
                    IsPublished = input.IsPublished,
                    MetaDescription = input.MetaDescription,
                    MetaKeywords = input.MetaKeywords,
                    MetaTitle = input.MetaTitle,
                };
                if (contentItem.SortOrder <= 0)
                {
                    contentItem.SortOrder = (await Query().MaxAsync(x => (int?)x.SortOrder) ?? 0) + 1;
                }

                var result = await CreateWithViewAsync(contentItem, GetContentItemById, x => x.Id);
                if (!result.Success)
                    return result;
                var contentItemId = result.Data.Id;
                var tagIds = input.TagIds?.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(Guid.Parse).ToList() ?? new List<Guid>();
                var contentItemTags = await _contentItemTagService.GetByContentItemTagsAsync(contentItemId);
                var tagsToRemove = contentItemTags.Where(r => !tagIds.Contains(r.TagId)).ToList();
                foreach (var tag in tagsToRemove)
                {
                    await _contentItemTagService.DeleteAsync(tag.Id);
                }

                if (tagIds.Any())
                {
                    foreach (var tagId in tagIds)
                    {
                        var contentItemTag = new ContentItemTagDto
                        {
                            TagId = tagId,
                            ContentItemId = contentItemId
                        };
                        await _contentItemTagService.CreateAsync(contentItemTag);
                    }
                }
                result.Message = successMessage;
                return result;

            }
            catch (Exception ex)
            {
                await _transactionService.RollbackAsync();
                var result = new ResultDto<ContentItemCrud>
                {
                    Success = false,
                    Message = errorMessage
                };
                result.Errors.Add(ex.Message);
                return result;
            }
        }

        public async Task<ResultDto<ContentItemCrud>> UpdateAsync(ContentItemCrud input)
        {
            var(successMessage, errorMessage) = await _messageService.Value.GetSaveMessagesAsync();
            try
            {
                await SetContentTypeAsync(input);
                if (input.Id == null)
                {
                    return new ResultDto<ContentItemCrud>
                    {
                        Success = false,
                        Message = await _messageService.Value.GetMessageAsync(LocalizationKeys.IdRequired)
                    };
                }

                var validation = await _modelValidationService.ValidateAsync(input);
                if (!validation.Success)
                    return new ResultDto<ContentItemCrud>
                    {
                        Success = false,
                        Message = await _messageService.Value.GetMessageAsync(LocalizationKeys.ValidationFailed, "Form has errors. Please fix them."),
                        Errors = validation.Data
                    };
                var errors = await QueryValidationHelper.ValidateUniquenessAsync(
                      await GetAllQuery(),
                      input.Id,
                      (
                          x => x.Slug != null &&
     input.Slug != null &&
     x.Slug.ToLower() == input.Slug.ToLower() && x.ContentType==input.ContentType,
                          "این اسلاگ قبلاً ثبت شده است"
                      )
                  );
                if (errors.Any())
                {
                    return new ResultDto<ContentItemCrud>
                    {
                        Success = false,
                        Message = "اطلاعات آیتم‌ها تکراری است",
                        Errors = errors
                    };
                }
                // 1️⃣ به‌روزرسانی کاربر
                var updateDto = new ContentItemDto
                {
                    Id = input.Id,
                    Title = input.Title,
                    Content = input.Content,
                    Summary = input.Summary,
                    PublishedAt = input.PublishedAt,
                    PageId = input.ParentId,
                    ImageUrl = input.ImageUrl,
                    ImageAlt = input.ImageAlt,
                    ExternalUrl = input.ExternalUrl,
                    AuthorAvatarUrl = input.AuthorAvatarUrl,
                    AuthorName = input.AuthorName,
                    AuthorTitle = input.AuthorTitle,
                    CategoryId = input.CategoryId,
                    ContentType = input.ContentType,
                    IsActive = input.IsActive,
                    SortOrder = input.SortOrder,
                    Slug = input.Slug,
                    SourceTitle = input.SourceTitle,
                    SourceUrl = input.SourceUrl,
                    ImageDetailUrl = input.ImageDetailUrl,
                    ImageDetailAlt = input.ImageDetailAlt,
                    IsPublished = input.IsPublished,
                    MetaDescription = input.MetaDescription,
                    MetaKeywords = input.MetaKeywords,
                    MetaTitle = input.MetaTitle,
                };
                updateDto.Content = Velora.Application.Shared.Infrastructure.ConvertHtml.ConvertH1ToH2(input.Content);
                var ContentItemResult = await UpdateAsync(updateDto, input.Id);
                if (!ContentItemResult.Success)
                {
                    return new ResultDto<ContentItemCrud>
                    {
                        Success = false,
                        Message = ContentItemResult.Message,
                        Errors = ContentItemResult.Errors
                    };
                }

                var ContentItemId = ContentItemResult.Data.Id;
                var TagIds = input.TagIds?.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(Guid.Parse).ToList();
                var ContentItemTags = await _contentItemTagService.GetByContentItemTagsAsync(ContentItemId);
                foreach (var r in ContentItemTags)
                {
                    await _contentItemTagService.DeleteAsync(r.Id);
                }

                if (TagIds.Any())
                {
                    foreach (var Tag in TagIds)
                    {
                        var ContentItemTag = new ContentItemTagDto
                        {
                            TagId = Tag,
                            ContentItemId = ContentItemId
                        };
                        await _contentItemTagService.CreateAsync(ContentItemTag);
                    }
                }

                await _transactionService.CommitAsync();
                var viewResult = await GetContentItemById(input.Id);
                if (viewResult == null)
                {
                    return new ResultDto<ContentItemCrud>
                    {
                        Success = false,
                        Message = "اطلاعات پس از ویرایش قابل دریافت نیست."
                    };
                }

                return new ResultDto<ContentItemCrud>
                {
                    Success = true,
                    Message = successMessage,
                    Data = viewResult
                };
            }
            catch (Exception ex)
            {
                await _transactionService.RollbackAsync();
                var result = new ResultDto<ContentItemCrud>
                {
                    Success = false,
                    Message = errorMessage,
                };
                result.Errors.Add(ex.Message);
                return result;
            }
        }
        private async Task SetContentTypeAsync(ContentItemCrud dto)
        {
            if (dto.ParentId == null)
                return;

            var page = await _pageService.Value.GetByIdAsync(dto.ParentId);

            if (page == null|| page.Data == null)
                return;

            dto.ContentType = page.Data.Slug?.ToLowerInvariant() switch
            {
                "news" => "0",
                "articles" => "1",
                _ => dto.ContentType
            };
        }
        public async Task<ResultDto<BulkInsertResult>> BulkInsertAsync(Stream excelStream)
        {
            var createdContentItems = new List<ContentItemDto>();
            var errors = new List<string>();
            var(successMessage, errorMessage) = await _messageService.Value.GetSaveMessagesAsync();
            var errorFileTitle = await _messageService.Value.GetMessageAsync(LocalizationKeys.ErrorFile);
            try
            {
                var(dt, rowContexts) = excelStream.LoadExcelWithErrors();
                var ContentItems = dt.ToModelList<ContentItemCrud>();
                for (int i = 0; i < ContentItems.Count; i++)
                {
                    var ContentItem = ContentItems[i];
                    var context = rowContexts[i];
                    var createResult = await CreateAsync(ContentItem);
                    if (createResult.Success && createResult.Data != null)
                    {
                        createdContentItems.Add(createResult.Data);
                    }
                    else
                    {
                        string errorMsg = createResult.Errors != null && createResult.Errors.Any() ? string.Join("; ", createResult.Errors) : !string.IsNullOrWhiteSpace(createResult.Message) ? createResult.Message : "Unknown error";
                        dt.SetRowError(context.DataTableRowIndex, errorMsg);
                        errors.Add($"Row {context.ExcelRowNumber}: {errorMsg}");
                    }
                }

                await _transactionService.CommitAsync();
                string? errorFileUrl = null;
                if (errors.Any())
                {
                    errorFileUrl = dt.SaveErrorExcel(_env.WebRootPath!, _config);
                }

                return new ResultDto<BulkInsertResult>
                {
                    Success = errors.Count == 0,
                    Message = errors.Count == 0 ? successMessage : errorFileTitle,
                    Data = new BulkInsertResult
                    {
                        InsertedCount = createdContentItems.Count,
                        ErrorCount = errors.Count,
                        ErrorFileUrl = errorFileUrl
                    },
                    Errors = errors
                };
            }
            catch (Exception ex)
            {
                await _transactionService.RollbackAsync();
                return new ResultDto<BulkInsertResult>
                {
                    Success = false,
                    Message = errorFileTitle,
                    Errors = new List<string>
                    {
                        ex.Message
                    }
                };
            }
        }

        public async Task<byte[]> ExportAsync(bool exportCurrentContentItem, int ContentItemNumber, int ContentItemSize)
        {
            // 1️⃣ گرفتن همه داده‌ها از query
            var query = await GetAllViews(); // IQueryable<Resource>
            // 2️⃣ Paging و Mapping به DTO
            List<ContentItemCrud> data;
            if (exportCurrentContentItem)
            {
                data = query.Skip((ContentItemNumber - 1) * ContentItemSize).Take(ContentItemSize).ToList();
            }
            else
            {
                data = query.ToList();
            }

            var resource = _mapper.Map<List<ContentItemCrud>>(data);
            // 3️⃣ تولید Template اکسل با Lookup (مثلاً 5 ردیف خالی اضافه)
            var templateBytes = await _excelTemplateService.Value.GenerateTemplateWithLookupsAsync(LookupEntities.ContentItem, // نام مدل DTO
 data.Count + 5);
            // 4️⃣ پر کردن داده‌ها در Template با Extension Method
            var resultBytes = templateBytes.FillDataIntoTemplate(data, startRow: 3);
            return resultBytes;
        }

        public async Task<ContentItemCrud?> GetContentItemById(Guid id)
        {
            return await GetSqlViewByIdQueryable<SqlContentItemView, ContentItemCrud>(id);
        }

        public async Task<PagedResultDto<ContentItemListDto>> GetPagedAsync(Guid? pageId, int page = 1, int pageSize = 10, string? categorySlug = null, string? search = null, string? contentType = null, string sort = "newest")
        {
            try
            {
                // =========================
                // 1. BASE QUERY
                // =========================
                var query = Query().Include(c => c.Category).Include(c => c.ContentItemTags).ThenInclude(ct => ct.Tag).Where(x => x.IsActive && x.IsPublished && !x.IsDeleted);
                // =========================
                // 2. FILTER: PAGE
                // =========================
                if (pageId != null)
                {
                    query = query.Where(x => x.PageId == pageId);
                }

                // =========================
                // 3. FILTER: CONTENT TYPE
                // =========================
                if (!string.IsNullOrWhiteSpace(contentType))
                {
                    query = query.Where(x => x.ContentType == contentType);
                }

                // =========================
                // 4. FILTER: CATEGORY
                // =========================
                // =========================
                // 4. FILTER: CATEGORY
                // =========================
                if (!string.IsNullOrWhiteSpace(categorySlug))
                {
                    var slug = categorySlug.Trim();

                    query = query.Where(x =>
                        x.Category != null &&
                        x.Category.Slug == slug
                    );
                }

                // =========================
                // 5. SEARCH
                // =========================
                if (!string.IsNullOrWhiteSpace(search))
                {
                    var searchText = search.Trim();
                    query = query.Where(x => x.Title.Contains(searchText) || (x.Summary != null && x.Summary.Contains(searchText)) || x.ContentItemTags.Any(ct => ct.Tag != null && (ct.Tag.Name.Contains(searchText) || ct.Tag.Slug.Contains(searchText))));
                }

                // =========================
                // 6. SORT
                // =========================
                query = sort switch
                {
                    "oldest" => query.OrderBy(x => x.PublishedAt),
                    "title" => query.OrderBy(x => x.Title),
                    _ => query.OrderByDescending(x => x.PublishedAt)};
                // =========================
                // 7. TOTAL COUNT
                // =========================
                var totalCount = await query.CountAsync();
                // =========================
                // 8. PAGING
                // =========================
                var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ProjectTo<ContentItemListDto>(_mapper.ConfigurationProvider).ToListAsync();
                // =========================
                // 9. RETURN
                // =========================
                return new PagedResultDto<ContentItemListDto>
                {
                    TotalCount = totalCount,
                    Items = items
                };
            }
            catch (Exception ex)
            {
                return new PagedResultDto<ContentItemListDto>
                {
                    TotalCount = 0,
                    Items = new List<ContentItemListDto>()
                };
            }
        }

        public async Task<List<ContentItemListDto>> GetRelatedAsync(
            Guid contentItemId,
            int count = 3)
        {
            // =========================
            // 1. VALIDATE COUNT
            // =========================

            count = Math.Clamp(count, 1, 12);

            // =========================
            // 2. CURRENT CONTENT
            // =========================

            var currentItem = await Query()
                .AsNoTracking()
                .Where(x =>
                    x.Id == contentItemId &&
                    x.IsActive &&
                    x.IsPublished &&
                    !x.IsDeleted)
                .Select(x => new
                {
                    x.Id,
                    x.PageId,
                    x.CategoryId,
                    x.ContentType,

                    TagIds = x.ContentItemTags
                        .Select(t => t.TagId)
                        .ToList()
                })
                .FirstOrDefaultAsync();

            if (currentItem == null)
            {
                return new List<ContentItemListDto>();
            }

            // =========================
            // 3. BASE QUERY
            // =========================

            var query = Query()
                .AsNoTracking()
                .Where(x =>
                    x.Id != currentItem.Id &&
                    x.PageId == currentItem.PageId &&
                    x.ContentType == currentItem.ContentType &&
                    x.IsActive &&
                    x.IsPublished &&
                    !x.IsDeleted);

            // =========================
            // 4. RELATED CONTENT SCORE
            // =========================

            var tagIds = currentItem.TagIds;

            var items = await query

                // Same category first
                .OrderByDescending(x =>
                    currentItem.CategoryId != null &&
                    x.CategoryId == currentItem.CategoryId)

                // Shared tags
                .ThenByDescending(x =>
                    x.ContentItemTags.Count(t =>
                        tagIds.Contains(t.TagId)))

                // Newest content
                .ThenByDescending(x => x.PublishedAt)

                // Stable ordering
                .ThenBy(x => x.Id)

                .Take(count)

                .ProjectTo<ContentItemListDto>(
                    _mapper.ConfigurationProvider)

                .ToListAsync();

            return items;
        }

    }
}