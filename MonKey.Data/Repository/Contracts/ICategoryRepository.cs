namespace MonKey.Data.Repository.Contracts
{
    using Models;

    public interface ICategoryRepository
    {
        Task<IEnumerable<Category>> GetUserCategoriesAsync(Guid userId);
        Task<IEnumerable<Icon>> GetAllIconsAsync();
        Task<Category?> GetUserCategoryByIdAsync(Guid userId, Guid categoryId);
        Task<bool> CategoryNameExistsAsync(Guid userId, CategoryType categoryType, string name, Guid? excludedCategoryId = null);
        Task<int> CountTransactionsAsync(Guid userId, Guid categoryId);
        Task<bool> CreateCategoryAsync(Category category);
        Task<bool> CreateCategoriesAsync(IEnumerable<Category> categories);
        Task<bool> UpdateUserCategoryAsync(Guid userId, Guid categoryId, string name, CategoryType categoryType, Guid iconId);
        Task<bool> DeleteUserCategoryAsync(Guid userId, Guid categoryId);
    }
}
