namespace MonKey.Data.Repository.Contracts
{
    using Models;

    public interface ICategoryRepository
    {
        Task<IEnumerable<Category>> GetAllCategoriesAsync();
        Task<IEnumerable<Icon>> GetAllIconsAsync();
        Task<Category?> GetCategoryByIdAsync(Guid id);
        Task<bool> CreateCategoryAsync(Category category);
        Task<bool> UpdateCategoryAsync(Category category);
        Task<bool> DeleteCategoryAsync(Category category);
    }
}
