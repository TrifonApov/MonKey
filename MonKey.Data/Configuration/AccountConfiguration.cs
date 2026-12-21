namespace MonKey.Data.Configuration
{
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using Models;

    public class AccountConfiguration : IEntityTypeConfiguration<Account>
    {
        public void Configure(EntityTypeBuilder<Account> entity)
        {
            // The default (Cascade) would delete every account that uses a deleted currency.
            entity
                .HasOne(account => account.Currency)
                .WithMany()
                .HasForeignKey(account => account.CurrencyId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
