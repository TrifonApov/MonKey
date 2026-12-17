namespace MonKey.Services.Core.Contracts
{
    using Data.Models;
    using Models.Category;

    public interface ICategoryService
    {
        Task<IEnumerable<CategoryDto>> GetUserCategoriesAsync(Guid userId);
        Task<IEnumerable<CategoryIconDto>> GetAllIconsAsync();
        Task<CategoryDto?> GetUserCategoryByIdAsync(Guid userId, Guid categoryId);
        Task<bool> IsCategoryNameTakenAsync(Guid userId, CategoryType categoryType, string name, Guid? excludedCategoryId = null);
        Task<int> GetTransactionCountAsync(Guid userId, Guid categoryId);
        Task<CategoryDto> CreateCategoryAsync(Guid userId, CategoryDto categoryDto);
        Task CreateDefaultCategoriesAsync(Guid userId);
        Task UpdateCategoryAsync(Guid userId, Guid categoryId, CategoryDto categoryDto);
        Task DeleteCategoryAsync(Guid userId, Guid categoryId);
    }
}
