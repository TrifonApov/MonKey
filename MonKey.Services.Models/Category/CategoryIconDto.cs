namespace MonKey.Services.Models.Category
{
    using Data.Models;
    using AutoMapping;

    public class CategoryIconDto : IMapFrom<Icon>
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = null!;

        public string Url { get; set; } = null!;
    }
}
