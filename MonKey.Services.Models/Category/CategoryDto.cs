namespace MonKey.Services.Models.Category
{
    using AutoMapper;
    using AutoMapping;
    using Data.Models;

    public class CategoryDto : IMapFrom<Category>, IMapTo<Category>, IHaveCustomMappings
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = null!;

        public Guid IconId { get; set; }

        public string? IconUrl { get; set; }

        public CategoryType CategoryType { get; set; }

        public void CreateMappings(IProfileExpression configuration)
        {
            configuration
                .CreateMap<Category, CategoryDto>()
                .ForMember(dto => dto.IconUrl, options => options.MapFrom(category => category.Icon.Url));
        }
    }
}
