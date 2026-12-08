namespace MonKey.Data.Configuration
{
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using Models;

    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> entity)
        {
            entity.ToTable(t => t.HasCheckConstraint(
                "CK_Categories_CategoryType",
                "[CategoryType] IN (N'Income', N'Outcome')"));

            entity.Property(t => t.CategoryType)
                .HasConversion<string>()
                .HasMaxLength(20);

            entity.HasData(SeedCategories());
        }

        private IEnumerable<Category> SeedCategories()
        {
            return new List<Category>
            {
                new Category { Id = new Guid("f219c4b8-3df0-4d40-9b33-7df39b3eaf01"), Name = "Salary", IconUrl = string.Empty, CategoryType = CategoryType.Income },
                new Category { Id = new Guid("f219c4b8-3df0-4d40-9b33-7df39b3eaf02"), Name = "Food", IconUrl = string.Empty, CategoryType = CategoryType.Outcome },
                new Category { Id = new Guid("f219c4b8-3df0-4d40-9b33-7df39b3eaf03"), Name = "Housing", IconUrl = string.Empty, CategoryType = CategoryType.Outcome },
                new Category { Id = new Guid("f219c4b8-3df0-4d40-9b33-7df39b3eaf04"), Name = "Transport", IconUrl = string.Empty, CategoryType = CategoryType.Outcome },
                new Category { Id = new Guid("f219c4b8-3df0-4d40-9b33-7df39b3eaf05"), Name = "Utilities", IconUrl = string.Empty, CategoryType = CategoryType.Outcome },
                new Category { Id = new Guid("f219c4b8-3df0-4d40-9b33-7df39b3eaf06"), Name = "Healthcare", IconUrl = string.Empty, CategoryType = CategoryType.Outcome },
                new Category { Id = new Guid("f219c4b8-3df0-4d40-9b33-7df39b3eaf07"), Name = "Shopping", IconUrl = string.Empty, CategoryType = CategoryType.Outcome },
                new Category { Id = new Guid("f219c4b8-3df0-4d40-9b33-7df39b3eaf08"), Name = "Leisure", IconUrl = string.Empty, CategoryType = CategoryType.Outcome },
                new Category { Id = new Guid("f219c4b8-3df0-4d40-9b33-7df39b3eaf09"), Name = "Education", IconUrl = string.Empty, CategoryType = CategoryType.Outcome },
                new Category { Id = new Guid("f219c4b8-3df0-4d40-9b33-7df39b3eaf10"), Name = "Other", IconUrl = string.Empty, CategoryType = CategoryType.Outcome }
            };
        }
    }
}
