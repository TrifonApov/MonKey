namespace MonKey.Data
{
    using Microsoft.AspNetCore.DataProtection.EntityFrameworkCore;
    using Microsoft.AspNetCore.Identity;
    using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore;
    using Models;
    using System.Reflection;

    public class MonkeyDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>, IDataProtectionKeyContext
    {
        public MonkeyDbContext(DbContextOptions<MonkeyDbContext> options) 
            : base(options)
        {

        }

        public DbSet<Account> Accounts { get; set; } = null!;

        public DbSet<Category> Categories { get; set; } = null!;

        public DbSet<Currency> Currencies { get; set; } = null!;
        
        public DbSet<Transaction> Transactions{ get; set; } = null!;
        public DbSet<Icon> Icons{ get; set; } = null!;

        public DbSet<DataProtectionKey> DataProtectionKeys { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
    }
}
