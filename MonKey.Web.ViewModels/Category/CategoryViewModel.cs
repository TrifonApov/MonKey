namespace MonKey.Web.ViewModels.Category
{
    using System.ComponentModel.DataAnnotations;
    using MonKey.Data.Common;
    using MonKey.Data.Models;
    using Services.AutoMapping;
    using Services.Models.Category;

    public class CategoryViewModel : IMapFrom<CategoryDto>, IMapTo<CategoryDto>
    {
        public Guid Id { get; set; }

        [Required]
        [StringLength(EntityValidation.Category.CategoryNameMaxLength, MinimumLength = EntityValidation.Category.CategoryNameMinLength)]
        public string Name { get; set; } = null!;

        public Guid IconId { get; set; }

        public string? IconUrl { get; set; }

        public CategoryType CategoryType { get; set; }
    }
}
