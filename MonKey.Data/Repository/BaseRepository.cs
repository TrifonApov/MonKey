namespace MonKey.Data.Repository
{
    using Microsoft.EntityFrameworkCore;

    public class BaseRepository
    {
        private const int MaxSaveAttempts = 5;

        private bool isDisposed = false;
        private readonly MonkeyDbContext dbContext;

        protected BaseRepository(MonkeyDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        protected MonkeyDbContext DbContext => dbContext;

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected void Dispose(bool disposing)
        {
            if (!isDisposed)
            {
                if (disposing)
                {
                    dbContext.Dispose();
                }
            }

            isDisposed = true;
        }

        /// <summary>
        /// Runs an operation that loads data, changes it and saves. If another request changed the
        /// same account in the meantime (see Account.RowVersion), nothing was saved: the operation
        /// runs again from the start with fresh data. It must therefore load everything it changes.
        /// </summary>
        protected async Task<T> RetryOnConflictAsync<T>(Func<Task<T>> operation)
        {
            for (int attempt = 1; ; attempt++)
            {
                try
                {
                    return await operation();
                }
                catch (DbUpdateConcurrencyException) when (attempt < MaxSaveAttempts)
                {
                    // Forget the outdated entities, or the next attempt would get them back.
                    DbContext.ChangeTracker.Clear();

                    // A short random pause, so competing requests don't collide again.
                    await Task.Delay(Random.Shared.Next(10, 50) * attempt);
                }
            }
        }

        protected async Task<int> SaveChangesAsync()
        {
            return await DbContext.SaveChangesAsync();
        }
    }
}
