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
            entity
                .HasOne(c => c.Icon)
                .WithMany(i=>i.Categories)
                .HasForeignKey(c => c.IconId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
