using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Velora.Application.Shared.Dtos;

namespace Velora.Application.Shared.Services
{
    public interface IContentItemService : IGenericService<SqlContentItem, SqlContentItem, ContentItemDto>, IBaseService
    {
        Task<IQueryable<ContentItemCrud>> GetAllViews();
        Task<ResultDto<ContentItemDto>> CreateAsync(ContentItemCrud input);
        Task<ResultDto<ContentItemCrud>> UpdateAsync(ContentItemCrud input);
        Task<ResultDto<BulkInsertResult>> BulkInsertAsync(Stream excelStream);
        Task<byte[]> ExportAsync(
bool exportCurrentPage,
int pageNumber,
int pageSize);
        Task<PagedResultDto<ContentItemListDto>> GetPagedAsync(
    Guid? pageId,
    int page = 1,
    int pageSize = 10,
    string? categorySlug = null,
    string? search = null,
    string? contentType = null,
    string sort = "newest");
    
        Task<ContentItemCrud?> GetContentItemById(Guid id);

        Task<ResultDto<ContentItemCrud>> CreateAdvancedAsync(ContentItemCrud input);
        Task<List<ContentItemListDto>> GetRelatedAsync(
            Guid contentItemId,
            int count = 3);
}
}
