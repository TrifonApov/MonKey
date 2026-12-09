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

        public async Task<IEnumerable<Category>> GetAllCategoriesAsync()
        {
            IEnumerable<Category> categories = await DbContext
                .Categories
                .OrderBy(c => c.CategoryType)
                .ThenBy(c => c.Name)
                .Include(c => c.Icon)
                .AsNoTracking()
                .ToArrayAsync();

            return categories;
        }

        public async Task<IEnumerable<Icon>> GetAllIconsAsync()
        {
            return await DbContext
                .Icons
                .AsNoTracking()
                .OrderBy(icon => icon.Name)
                .ToArrayAsync();
        }

        public async Task<Category?> GetCategoryByIdAsync(Guid id)
        {
            return await DbContext
                .Categories
                .Include(c => c.Icon)
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<bool> CreateCategoryAsync(Category category)
        {
            await DbContext.Categories.AddAsync(category);

            int result = await DbContext.SaveChangesAsync();

            return result > 0;
        }

        public async Task<bool> UpdateCategoryAsync(Category category)
        {
            DbContext.Categories.Update(category);
            int result = await DbContext.SaveChangesAsync();
            return result > 0;
        }

        public async Task<bool> DeleteCategoryAsync(Category category)
        {
            DbContext.Categories.Remove(category);
            int result = await DbContext.SaveChangesAsync();
            return result > 0;
        }
    }
}
