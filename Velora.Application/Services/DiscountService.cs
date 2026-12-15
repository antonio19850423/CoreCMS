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
using Velora.Infrastructure.ORM.Interfaces.MyApp.Orm.Interfaces;

namespace Velora.Application.Services
{
    public class DiscountService : GenericService<SqlDiscount, SqlDiscount, DiscountDto>, IDiscountService
    {
        private readonly ISqlRepository<SqlDiscount> _sqlrepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ITransactionService _transactionService;
        private readonly IModelValidationService _modelValidationService;
        protected readonly Lazy<ILocalizationMessageService> _messageService;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _config;
        private readonly Lazy<IExcelTemplateService> _excelTemplateService;
        private readonly IDiscountService _roleDiscountService;
        protected readonly ICurrentUserService _currentUserService;
        public DiscountService(ISqlRepository<SqlDiscount> sqlRepository, IPosgreSqlRepository<SqlDiscount> pgRepository, IMapper mapper, IConfiguration configuration, ITransactionService transactionService, IWebHostEnvironment env, Lazy<ILocalizationMessageService> messageService, IModelValidationService modelValidationService, IConfiguration config, Lazy<IExcelTemplateService> excelTemplateService, ICurrentUserService currentUserService) : base(sqlRepository, pgRepository, mapper, configuration, messageService, currentUserService)
        {
            _mapper = mapper;
            _transactionService = transactionService;
            _messageService = messageService;
            _modelValidationService = modelValidationService;
            _env = env;
            _config = config;
            _excelTemplateService = excelTemplateService;
            _currentUserService = currentUserService;
        }

        public async Task<IQueryable<DiscountCrud>> GetAllViews()
        {
            return await GetAllViewQueryable<SqlDiscountView, SqlDiscountView, DiscountCrud>();
        }

        public async Task<ResultDto<DiscountDto>> CreateAsync(DiscountCrud input)
        {
            var(successMessage, errorMessage) = await _messageService.Value.GetSaveMessagesAsync();
            try
            {
                var validation = await _modelValidationService.ValidateAsync(input);
                if (!validation.Success)
                    return new ResultDto<DiscountDto>
                    {
                        Success = false,
                        Message = await _messageService.Value.GetMessageAsync(LocalizationKeys.ValidationFailed, "Form has errors. Please fix them."),
                        Errors = validation.Data
                    };
                if (input.StartDate >= input.EndDate)
                {
                    return new ResultDto<DiscountDto>
                    {
                        Success = false,
                        Message = "تاریخ پایان باید بعد از تاریخ شروع باشد."
                    };
                }

                var discountError = ValidateDiscountValue(input.DiscountType, input.DiscountValue);
                if (discountError != null)
                {
                    return new ResultDto<DiscountDto>
                    {
                        Success = false,
                        Message = discountError
                    };
                }

                var Discount = new DiscountDto
                {
                    DiscountType = input.DiscountType,
                    DiscountValue = input.DiscountValue,
                    EndDate = input.EndDate,
                    IsActive = input.IsActive,
                    Name = input.Name,
                    StartDate = input.StartDate,
                };
                var DiscountResult = await CreateAsync(Discount);
                if (!DiscountResult.Success)
                    return DiscountResult;
                await _transactionService.CommitAsync();
                return DiscountResult;
            }
            catch (Exception ex)
            {
                await _transactionService.RollbackAsync();
                var result = new ResultDto<DiscountDto>
                {
                    Success = false,
                    Message = errorMessage,
                };
                result.Errors.Add(ex.Message);
                return result;
            }
        }

        public async Task<ResultDto<DiscountCrud>> CreateAdvancedAsync(DiscountCrud input)
        {
            var(successMessage, errorMessage) = await _messageService.Value.GetSaveMessagesAsync();
            try
            {
                if (input.StartDate >= input.EndDate)
                {
                    return new ResultDto<DiscountCrud>
                    {
                        Success = false,
                        Message = "تاریخ پایان باید بعد از تاریخ شروع باشد."
                    };
                }

                var discountError = ValidateDiscountValue(input.DiscountType, input.DiscountValue);
                if (discountError != null)
                {
                    return new ResultDto<DiscountCrud>
                    {
                        Success = false,
                        Message = discountError
                    };
                }
                var validation = await _modelValidationService.ValidateAsync(input);
                if (!validation.Success)
                    return new ResultDto<DiscountCrud>
                    {
                        Success = false,
                        Message = await _messageService.Value.GetMessageAsync(LocalizationKeys.ValidationFailed, "Form has errors. Please fix them."),
                        Errors = validation.Data
                    };

                var discount = new DiscountDto
                {
                    DiscountType = input.DiscountType,
                    DiscountValue = input.DiscountValue,
                    EndDate = input.EndDate,
                    IsActive = input.IsActive,
                    Name = input.Name,
                    StartDate = input.StartDate
                };
                var result = await CreateWithViewAsync(discount, GetDiscountById, x => x.Id);
                if (result.Success)
                    result.Message = successMessage;
                return result;
            }
            catch (Exception ex)
            {
                await _transactionService.RollbackAsync();
                var result = new ResultDto<DiscountCrud>
                {
                    Success = false,
                    Message = errorMessage
                };
                result.Errors.Add(ex.Message);
                return result;
            }
        }

        public async Task<ResultDto<DiscountCrud>> UpdateAsync(DiscountCrud input)
        {
            var(successMessage, errorMessage) = await _messageService.Value.GetSaveMessagesAsync();
            try
            {
                if (input.Id == null)
                {
                    return new ResultDto<DiscountCrud>
                    {
                        Success = false,
                        Message = await _messageService.Value.GetMessageAsync(LocalizationKeys.IdRequired)
                    };
                }

                var validation = await _modelValidationService.ValidateAsync(input);
                if (!validation.Success)
                    return new ResultDto<DiscountCrud>
                    {
                        Success = false,
                        Message = await _messageService.Value.GetMessageAsync(LocalizationKeys.ValidationFailed, "Form has errors. Please fix them."),
                        Errors = validation.Data
                    };
                if (input.StartDate >= input.EndDate)
                {
                    return new ResultDto<DiscountCrud>
                    {
                        Success = false,
                        Message = "تاریخ پایان باید بعد از تاریخ شروع باشد."
                    };
                }

                var discountError = ValidateDiscountValue(input.DiscountType, input.DiscountValue);
                if (discountError != null)
                {
                    return new ResultDto<DiscountCrud>
                    {
                        Success = false,
                        Message = discountError
                    };
                }

                // 1️⃣ به‌روزرسانی کاربر
                var updateDto = new DiscountDto
                {
                    Id = input.Id,
                    DiscountType = input.DiscountType,
                    DiscountValue = input.DiscountValue,
                    EndDate = input.EndDate,
                    IsActive = input.IsActive,
                    Name = input.Name,
                    StartDate = input.StartDate,
                };
                var DiscountResult = await UpdateAsync(updateDto, input.Id);
                if (!DiscountResult.Success)
                {
                    return new ResultDto<DiscountCrud>
                    {
                        Success = false,
                        Message = DiscountResult.Message,
                        Errors = DiscountResult.Errors
                    };
                }

                await _transactionService.CommitAsync();
                var viewResult = await GetDiscountById(input.Id);
                if (viewResult == null)
                {
                    return new ResultDto<DiscountCrud>
                    {
                        Success = false,
                        Message = "اطلاعات پس از ویرایش قابل دریافت نیست."
                    };
                }

                return new ResultDto<DiscountCrud>
                {
                    Success = true,
                    Message = successMessage,
                    Data = viewResult
                };
            }
            catch (Exception ex)
            {
                await _transactionService.RollbackAsync();
                var result = new ResultDto<DiscountCrud>
                {
                    Success = false,
                    Message = errorMessage,
                };
                result.Errors.Add(ex.Message);
                return result;
            }
        }

        public async Task<ResultDto<BulkInsertResult>> BulkInsertAsync(Stream excelStream)
        {
            var createdDiscounts = new List<DiscountDto>();
            var errors = new List<string>();
            var(successMessage, errorMessage) = await _messageService.Value.GetSaveMessagesAsync();
            var errorFileTitle = await _messageService.Value.GetMessageAsync(LocalizationKeys.ErrorFile);
            try
            {
                var(dt, rowContexts) = excelStream.LoadExcelWithErrors();
                var Discounts = dt.ToModelList<DiscountCrud>();
                for (int i = 0; i < Discounts.Count; i++)
                {
                    var Discount = Discounts[i];
                    var context = rowContexts[i];
                    var createResult = await CreateAsync(Discount);
                    if (createResult.Success && createResult.Data != null)
                    {
                        createdDiscounts.Add(createResult.Data);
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
                        InsertedCount = createdDiscounts.Count,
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

        public async Task<List<ActiveDiscountDto>> GetActiveDiscountsAsync()
        {
            var now = DateTime.Now;
            var discounts = await Query().AsNoTracking().Where(x => x.IsActive && x.StartDate <= now && x.EndDate >= now).Include(x => x.DiscountItems).ToListAsync();
            return discounts.Select(x => new ActiveDiscountDto { Id = x.Id, Name = x.Name, DiscountType = x.DiscountType, DiscountValue = x.DiscountValue, StartDate = x.StartDate, EndDate = x.EndDate, Items = x.DiscountItems.Select(item => new ActiveDiscountItemDto { Id = item.Id, DiscountId = item.DiscountId, ProductId = item.ProductId, ProductVariantId = item.ProductVariantId, ProductBrandId = item.ProductBrandId, ProductCategoryId = item.ProductCategoryId, SortOrder = item.SortOrder }).ToList() }).ToList();
        }

        public DiscountCalculationResultDto CalculateDiscount(DiscountCalculationInput input, IReadOnlyList<ActiveDiscountDto> activeDiscounts)
        {
            var price = Math.Max(0m, input.Price);
            var now = DateTime.Now;
            var selected = activeDiscounts
                .Where(d => d.StartDate <= now && d.EndDate >= now &&
                    ValidateDiscountValue(d.DiscountType, d.DiscountValue) == null)
                .SelectMany(d => d.Items.Select(i => new { Discount = d, Item = i }))
                .Where(x =>
                    (x.Item.ProductVariantId.HasValue && x.Item.ProductVariantId != Guid.Empty && x.Item.ProductVariantId == input.ProductVariantId) ||
                    (x.Item.ProductId.HasValue && x.Item.ProductId != Guid.Empty && x.Item.ProductId == input.ProductId) ||
                    (x.Item.ProductBrandId.HasValue && x.Item.ProductBrandId != Guid.Empty && x.Item.ProductBrandId == input.ProductBrandId) ||
                    (x.Item.ProductCategoryId.HasValue && x.Item.ProductCategoryId != Guid.Empty && x.Item.ProductCategoryId == input.ProductCategoryId))
                .Select(x => new
                {
                    x.Discount,
                    x.Item,
                    Amount = Math.Min(price, x.Discount.DiscountType == 1
                        ? price * x.Discount.DiscountValue / 100m
                        : x.Discount.DiscountValue)
                })
                .Where(x => x.Amount > 0m)
                .OrderByDescending(x => x.Amount)
                .ThenByDescending(x => x.Item.ProductVariantId.HasValue ? 4 : x.Item.ProductId.HasValue ? 3 : x.Item.ProductBrandId.HasValue ? 2 : 1)
                .ThenBy(x => x.Item.SortOrder)
                .ThenBy(x => x.Discount.Id)
                .ThenBy(x => x.Item.Id)
                .FirstOrDefault();

            if (selected == null)
                return new DiscountCalculationResultDto
                {
                    HasDiscount = false,
                    OriginalPrice = price,
                    FinalPrice = price
                };

            return new DiscountCalculationResultDto
            {
                HasDiscount = true,
                DiscountId = selected.Discount.Id,
                DiscountItemId = selected.Item.Id,
                DiscountType = selected.Discount.DiscountType,
                DiscountValue = selected.Discount.DiscountValue,
                OriginalPrice = price,
                DiscountAmount = selected.Amount,
                FinalPrice = price - selected.Amount
            };
        }

        public async Task<byte[]> ExportAsync(bool exportCurrentDiscount, int DiscountNumber, int DiscountSize)
        {
            // 1️⃣ گرفتن همه داده‌ها از query
            var query = await GetAllViews(); // IQueryable<Resource>
            // 2️⃣ Paging و Mapping به DTO
            List<DiscountCrud> data;
            if (exportCurrentDiscount)
            {
                data = query.Skip((DiscountNumber - 1) * DiscountSize).Take(DiscountSize).ToList();
            }
            else
            {
                data = query.ToList();
            }

            var resource = _mapper.Map<List<DiscountCrud>>(data);
            // 3️⃣ تولید Template اکسل با Lookup (مثلاً 5 ردیف خالی اضافه)
            var templateBytes = await _excelTemplateService.Value.GenerateTemplateWithLookupsAsync(LookupEntities.Discount, // نام مدل DTO
 data.Count + 5);
            // 4️⃣ پر کردن داده‌ها در Template با Extension Method
            var resultBytes = templateBytes.FillDataIntoTemplate(data, startRow: 3);
            return resultBytes;
        }

        public async Task<DiscountCrud?> GetDiscountById(Guid id)
        {
            return await GetSqlViewByIdQueryable<SqlDiscountView, DiscountCrud>(id);
        }

        // Assumes 1 = percentage, 2 = fixed amount. Verify against the UI enum.
        private static string? ValidateDiscountValue(int type, decimal value)
        {
            if (type != 1 && type != 2)
                return "نوع تخفیف نامعتبر است.";
            if (value <= 0m)
                return "مقدار تخفیف باید بیشتر از صفر باشد.";
            if (type == 1 && value > 100m)
                return "درصد تخفیف نمی‌تواند بیشتر از ۱۰۰ باشد.";
            return null;
        }
    }
}
