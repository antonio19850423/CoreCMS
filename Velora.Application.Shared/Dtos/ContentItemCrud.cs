using Microsoft.AspNetCore.Components.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Velora.Application.Shared.Attributes;
using Velora.Application.Shared.Constants;

namespace Velora.Application.Shared.Dtos
{
    public class ContentItemCrud : BulkInsert
    {
        public Guid Id { get; set; }
        [ResourceColumn(FieldType = FieldTypes.Text, FormOrder = 1, GridOrder = 1, ShowInGrid = true, ShowInForm = true, MaxLength = 200, IsRequired = true)]
        public string? MetaTitle { get; set; }

        [ResourceColumn(FieldType = FieldTypes.Textarea, FormOrder = 2, GridOrder = 2, ShowInGrid = true, ShowInForm = true, MaxLength = 500, IsRequired = true)]
        public string? MetaDescription { get; set; }

        [ResourceColumn(FieldType = FieldTypes.Textarea, FormOrder = 3, GridOrder =3, ShowInGrid = true, ShowInForm = true, MaxLength = 500, IsRequired = true)]
        public string? MetaKeywords { get; set; }
        [ResourceColumn(FieldType = FieldTypes.Text, FormOrder = 4, GridOrder = 4, ShowInGrid = true, ShowInForm = true, MaxLength = 200,IsRequired =true)]
        public string? Slug { get; set; }
        [ResourceColumn(FieldType = FieldTypes.Text, FormOrder = 5, GridOrder = 5, ShowInGrid = true, ShowInForm = true, MaxLength = 250, IsRequired = true)]
        public string Title { get; set; } = null!;

        [ResourceColumn(FieldType = FieldTypes.Textarea, FormOrder = 6, GridOrder = 6, ShowInGrid = true, ShowInForm = true, MaxLength = 500, IsRequired = true)]
        public string? Summary { get; set; }
        [ResourceColumn(FieldType = FieldTypes.TextEditor, FormOrder = 7, GridOrder = 7, ShowInGrid = false, ShowInForm = true, IsRequired = true)]
        public string? Content { get; set; }
        public string ContentType { get; set; } = null!;
        [ResourceColumn(FieldType = FieldTypes.Lable, IsRequired = false, FormOrder = 8, GridOrder = 8, ShowInGrid = true, ShowInForm = true)]
        public string? ContentTypeName { get; set; }

        [ResourceColumn(FieldType = FieldTypes.Image, FormOrder = 9, GridOrder = 9, ShowInGrid = false, ShowInForm = true, MaxLength = 300)]
        public string? AuthorAvatarUrl { get; set; }

        [ResourceColumn(FieldType = FieldTypes.Text, FormOrder = 10, GridOrder = 10, ShowInGrid = false, ShowInForm = true, MaxLength = 150)]
        public string? AuthorName { get; set; }

        [ResourceColumn(FieldType = FieldTypes.Text, FormOrder = 11, GridOrder = 11, ShowInGrid = false, ShowInForm = true, MaxLength = 150)]
        public string? AuthorTitle { get; set; }

        [ResourceColumn(FieldType = FieldTypes.Textarea, FormOrder = 12, GridOrder = 12, ShowInGrid = false, ShowInForm = true, MaxLength = 500)]
        public string? ExternalUrl { get; set; }

        [ResourceColumn(FieldType = FieldTypes.Image, FormOrder = 13, GridOrder = 13, ShowInGrid = false, ShowInForm = true, MaxLength = 512)]
        public string? ImageUrl { get; set; }

        [ResourceColumn(FieldType = FieldTypes.Text, FormOrder = 14, GridOrder = 14, ShowInGrid = false, ShowInForm = true, MaxLength = 250)]
        public string? ImageAlt { get; set; }
        [ResourceColumn(FieldType = FieldTypes.Image, FormOrder = 15, GridOrder = 15, ShowInGrid = false, ShowInForm = true, MaxLength = 512)]
        public string? ImageDetailUrl { get; set; }

        [ResourceColumn(FieldType = FieldTypes.Text, FormOrder = 16, GridOrder = 16, ShowInGrid = false, ShowInForm = true, MaxLength = 250)]
        public string? ImageDetailAlt { get; set; }
        [ResourceColumn(FieldType = FieldTypes.Date, FormOrder = 17, GridOrder = 17, ShowInGrid = false, ShowInForm = true)]
        public DateTime? PublishedAt { get; set; }


        [ResourceColumn(FieldType = FieldTypes.Autocomplete, IsRequired = true, FormOrder = 18, GridOrder = 18, ShowInGrid = false, ShowInForm = true, EntityName = LookupEntities.ContentCategory,Route = "/api/ComboBox/ContentCategories", ServiceName = "contentCategoryView", LinkedFieldCode = "CategoryName")]
        public Guid? CategoryId { get; set; }

        [ResourceColumn(FieldType = FieldTypes.Autocomplete, IsRequired = false, FormOrder = 19, GridOrder = 19, ShowInGrid = false, ShowInForm = false, EntityName = LookupEntities.ContentCategory, Route = "/api/ComboBox/ContentCategories", ServiceName = "contentCategoryView", LinkedFieldCode = "CategoryId")]
        public string? CategoryName { get; set; }

        [ResourceColumn(FieldType = FieldTypes.Text, FormOrder = 20, GridOrder = 20, ShowInGrid = false, ShowInForm = true, MaxLength = 200)]
        public string? CategorySlug { get; set; }
        [ResourceColumn(FieldType = FieldTypes.MultiSelectBox, IsRequired = true, FormOrder =21, GridOrder = 21, ShowInGrid = false, ShowInForm = true, EntityName = LookupEntities.Tag, ServiceName = "tagView", LinkedFieldCode = "TagNames", Route = "/api/ComboBox/tags", SelectDisplayFields = "[\"name\",\"slug\"]")]
        public string TagIds { get; set; }
        [ResourceColumn(FieldType = FieldTypes.Text, IsRequired = true, FormOrder = 22, GridOrder = 22, ShowInGrid = true, ShowInForm = false, EntityName = LookupEntities.Tag, ServiceName = "tagView", LinkedFieldCode = "TagIds", Route = "/api/ComboBox/tags", SelectDisplayFields = "[\"name\",\"slug\"]")]
        public string? TagNames { get; set; }
        [ResourceColumn(FieldType = FieldTypes.Text, FormOrder = 23, GridOrder = 23, ShowInGrid = false, ShowInForm = true, MaxLength = 150)]
        public string? SourceTitle { get; set; }

        [ResourceColumn(FieldType = FieldTypes.Text, FormOrder = 24, GridOrder = 24, ShowInGrid = false, ShowInForm = true, MaxLength = 500)]
        public string? SourceUrl { get; set; }
        [ResourceColumn(FieldType = FieldTypes.Checkbox, FormOrder = 25, GridOrder = 25, ShowInGrid = true, ShowInForm = true)]
        public bool IsActive { get; set; }
        [ResourceColumn(FieldType = FieldTypes.Checkbox, FormOrder = 26, GridOrder = 26, ShowInGrid = true, ShowInForm = true)]
        public bool IsPublished { get; set; }

        [ResourceColumn(FieldType = FieldTypes.Number, FormOrder = 27, GridOrder = 27, ShowInGrid = true, ShowInForm = true)]
        public int SortOrder { get; set; }

        [ResourceColumn(FieldType = FieldTypes.Text, FormOrder = 28, GridOrder = 28, ShowInGrid = false, ShowInForm = false)]
        public Guid? ParentId { get; set; }

        [ResourceColumn(FieldType = FieldTypes.Text, FormOrder = 29, GridOrder = 29, ShowInGrid = true, ShowInForm = false)]
        public string CreatedAtPersian { get; set; }

        [ResourceColumn(FieldType = FieldTypes.Text, FormOrder = 30, GridOrder = 30, ShowInGrid = true, ShowInForm = false)]
        public string UpdatedAtPersian { get; set; }

        [ResourceColumn(FieldType = FieldTypes.Date, FormOrder = 31, GridOrder = 31, ShowInGrid = true, ShowInForm = false)]
        public string? CreatedByName { get; set; }

        [ResourceColumn(FieldType = FieldTypes.Date, FormOrder = 32, GridOrder = 32, ShowInGrid = true, ShowInForm = false)]
        public string? UpdatedByName { get; set; }
    }
}
