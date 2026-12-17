namespace MonKey.Data.Repository
{
    using Contracts;
    using Microsoft.EntityFrameworkCore;
    using Models;

    public class CategoryRepository : BaseRepository, ICategoryRepository
    {
        public CategoryRepository(MonkeyDbContext dbContext) 
            : base(dbContext)
        {
        }

        public async Task<IEnumerable<Category>> GetUserCategoriesAsync(Guid userId)
        {
            return await DbContext
                .Categories
                .Where(c => c.OwnerId == userId)
                .OrderBy(c => c.CategoryType)
                .ThenBy(c => c.Name)
                .Include(c => c.Icon)
                .AsNoTracking()
                .ToArrayAsync();
        }

        public async Task<IEnumerable<Icon>> GetAllIconsAsync()
        {
            return await DbContext
                .Icons
                .AsNoTracking()
                .OrderBy(icon => icon.Name)
                .ToArrayAsync();
        }

        public async Task<Category?> GetUserCategoryByIdAsync(Guid userId, Guid categoryId)
        {
            return await DbContext
                .Categories
                .Include(c => c.Icon)
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == categoryId && c.OwnerId == userId);
        }

        public async Task<bool> CategoryNameExistsAsync(Guid userId, CategoryType categoryType, string name, Guid? excludedCategoryId = null)
        {
            // The database collation is case-insensitive, so "food" and "Food" count as the same name.
            return await DbContext
                .Categories
                .AnyAsync(c => c.OwnerId == userId
                    && c.CategoryType == categoryType
                    && c.Name == name
                    && (excludedCategoryId == null || c.Id != excludedCategoryId));
        }

        public async Task<int> CountTransactionsAsync(Guid userId, Guid categoryId)
        {
            return await DbContext
                .Transactions
                .CountAsync(t => t.CategoryId == categoryId && t.Category!.OwnerId == userId);
        }

        public async Task<bool> CreateCategoryAsync(Category category)
        {
            await DbContext.Categories.AddAsync(category);

            return await DbContext.SaveChangesAsync() > 0;
        }

        public async Task<bool> CreateCategoriesAsync(IEnumerable<Category> categories)
        {
            await DbContext.Categories.AddRangeAsync(categories);

            return await DbContext.SaveChangesAsync() > 0;
        }

        public async Task<bool> UpdateUserCategoryAsync(Guid userId, Guid categoryId, string name, CategoryType categoryType, Guid iconId)
        {
            Category? category = await DbContext
                .Categories
                .FirstOrDefaultAsync(c => c.Id == categoryId && c.OwnerId == userId);

            if (category == null)
            {
                return false;
            }

            category.Name = name;
            category.CategoryType = categoryType;
            category.IconId = iconId;

            // Saving with nothing changed is still a success.
            await DbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteUserCategoryAsync(Guid userId, Guid categoryId)
        {
            Category? category = await DbContext
                .Categories
                .FirstOrDefaultAsync(c => c.Id == categoryId && c.OwnerId == userId);

            if (category == null)
            {
                return false;
            }

            DbContext.Categories.Remove(category);
            return await DbContext.SaveChangesAsync() > 0;
        }
    }
}
