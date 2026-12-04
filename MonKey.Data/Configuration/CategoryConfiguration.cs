namespace MonKey.Data.Configuration
{
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using Models;

    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> entity)
        {
            entity.HasData(
                new Category { Id = new Guid("f219c4b8-3df0-4d40-9b33-7df39b3eaf01"), Name = "Salary", IconUrl = string.Empty },
                new Category { Id = new Guid("f219c4b8-3df0-4d40-9b33-7df39b3eaf02"), Name = "Food", IconUrl = string.Empty },
                new Category { Id = new Guid("f219c4b8-3df0-4d40-9b33-7df39b3eaf03"), Name = "Housing", IconUrl = string.Empty },
                new Category { Id = new Guid("f219c4b8-3df0-4d40-9b33-7df39b3eaf04"), Name = "Transport", IconUrl = string.Empty },
                new Category { Id = new Guid("f219c4b8-3df0-4d40-9b33-7df39b3eaf05"), Name = "Utilities", IconUrl = string.Empty },
                new Category { Id = new Guid("f219c4b8-3df0-4d40-9b33-7df39b3eaf06"), Name = "Healthcare", IconUrl = string.Empty },
                new Category { Id = new Guid("f219c4b8-3df0-4d40-9b33-7df39b3eaf07"), Name = "Shopping", IconUrl = string.Empty },
                new Category { Id = new Guid("f219c4b8-3df0-4d40-9b33-7df39b3eaf08"), Name = "Leisure", IconUrl = string.Empty },
                new Category { Id = new Guid("f219c4b8-3df0-4d40-9b33-7df39b3eaf09"), Name = "Education", IconUrl = string.Empty },
                new Category { Id = new Guid("f219c4b8-3df0-4d40-9b33-7df39b3eaf10"), Name = "Other", IconUrl = string.Empty });
        }
    }
}
