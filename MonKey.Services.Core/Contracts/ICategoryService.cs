namespace MonKey.Services.Core.Contracts
{
    using Data.Models;
    using Models.Category;

    public interface ICategoryService
    {
        Task<IEnumerable<CategoryDto>> GetAllCategoriesAsync();
        Task<IEnumerable<CategoryIconDto>> GetAllIconsAsync();
        Task<CategoryDto?> GetCategoryByIdAsync(Guid categoryId);
        Task<CategoryDto> CreateCategoryAsync(CategoryDto categoryDto);
        Task UpdateCategoryAsync(Guid categoryId, CategoryDto categoryDto);
        Task DeleteCategoryAsync(Guid categoryId);
    }
}
