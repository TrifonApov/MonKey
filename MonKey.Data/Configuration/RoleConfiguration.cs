namespace MonKey.Data.Configuration
{
    using Microsoft.AspNetCore.Identity;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;

    public class RoleConfiguration : IEntityTypeConfiguration<IdentityRole<Guid>>
    {
        public void Configure(EntityTypeBuilder<IdentityRole<Guid>> entity)
        {
            // Only the role is seeded. Who has it is decided by hand: see Scripts/make-admin.sql.
            entity.HasData(new IdentityRole<Guid>
            {
                Id = new Guid("5d0c1f0e-6b0a-4c57-9a55-2f1f3a7f8e21"),
                Name = "Admin",
                NormalizedName = "ADMIN",
                ConcurrencyStamp = "b7a7f3c2-3a52-4f0e-8a53-0f6f0d9b1c44"
            });
        }
    }
}
