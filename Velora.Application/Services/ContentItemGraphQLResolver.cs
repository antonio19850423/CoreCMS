using HotChocolate;
using HotChocolate.Authorization;
using HotChocolate.Types;
using Velora.Application.Services;
using Velora.Application.Shared.Dtos;
using Velora.Application.Shared.Services;
[ExtendObjectType("Query")]
public class ContentItemGqlResolver : IContentItemGqlResolver
{
    IContentItemService _ContentItemService;
    public ContentItemGqlResolver(IContentItemService ContentItemService)
    {
        _ContentItemService = ContentItemService;
    }
    /// <summary>
    /// قوانین کلی GraphQL Resolver:
    /// - نام کلاس باید به GqlResolver ختم شود
    /// - نام Query باید به صورت EntityName + View و به شکل camelCase باشد
    /// - تمام فیلدهای nullable باید مقدار پیش‌فرض داشته باشند (جلوگیری از null)
    /// - View باید از مدل Sql<Entity>View استفاده کند
    /// - Entity و View باید در globalUsing.cs ثبت شده باشند
    /// - در تنظیمات GraphQL باید از AddTypeExtension استفاده شود
    /// - منطق بیزینسی داخل Resolver قرار نگیرد (فقط Mapping و Query)
    /// - عملیات Read/List فقط از طریق GraphQL انجام می‌شود (نه Service)
    /// </summary>
    /// <returns></returns>
    [Authorize]
    [GraphQLName("contentItemView")]
    [UsePaging(IncludeTotalCount = true)]
    [UseFiltering]
    [UseSorting]
    public async Task<IQueryable<ContentItemCrud>> ContentItemView()
    {
        var query = await _ContentItemService
            .GetAllViewQueryable<SqlContentItemView, SqlContentItemView, ContentItemCrud>();
        var result= query.Select(x => new ContentItemCrud
        {
            Id = x.Id,
            ParentId = x.ParentId,
            IsActive = x.IsActive,
            SortOrder = x.SortOrder,
            AuthorAvatarUrl = x.AuthorAvatarUrl??"",
            AuthorName = x.AuthorName ?? "" ,
            AuthorTitle = x.AuthorTitle ??"",
            CategoryId = x.CategoryId,
            CategoryName = x.CategoryName ??"",
            CategorySlug = x.CategorySlug ??"",
            Content=x.Content??"",
            ContentType = x.ContentType ??"",
            ExternalUrl = x.ExternalUrl ??"",
            ImageAlt = x.ImageAlt ??"",
            ImageUrl = x.ImageUrl ??"",
            PublishedAt = x.PublishedAt,
            Summary = x.Summary??"",
            Title = x.Title ??"",
            ShouldInsert = x.ShouldInsert,
            CreatedAtPersian = x.CreatedAtPersian??"",
            CreatedByName=x.CreatedByName ??"",
            UpdatedAtPersian= x.UpdatedAtPersian ?? "",
            UpdatedByName = x.UpdatedByName ?? "",
            Slug=x.Slug ??"",
            TagIds=x.TagIds??"",
            TagNames=x.TagNames??"",
            SourceTitle=x.SourceTitle ??"",
            SourceUrl=x.SourceUrl ??"",
            ImageDetailAlt=x.ImageDetailAlt ??"",
            ImageDetailUrl=x.ImageDetailUrl ??"",
            IsPublished=x.IsPublished,
            MetaDescription=x.MetaDescription ??"",
            ContentTypeName=x.ContentTypeName ??"",
            MetaKeywords=x.MetaKeywords ??"",
            MetaTitle = x.MetaTitle ?? ""
        });
        return result.OrderByDescending(x => x.PublishedAt);    
    }

}
