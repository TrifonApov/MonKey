namespace MonKey.Services.Core
{
    using AutoMapper;
    using Contracts;
    using Data.Models;
    using Data.Repository.Contracts;
    using GCommon.Exceptions;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Logging;
    using Models.Category;
    using static GCommon.OutputMessages.Category;

    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository categoryRepository;
        private readonly IMapper mapper;
        private readonly ILogger<CategoryService> logger;

        public CategoryService(ICategoryRepository categoryRepository, IMapper mapper, ILogger<CategoryService> logger)
        {
            this.categoryRepository = categoryRepository;
            this.mapper = mapper;
            this.logger = logger;
        }

        public async Task<IEnumerable<CategoryDto>> GetUserCategoriesAsync(Guid userId)
        {
            IEnumerable<Category> categories = await categoryRepository
                .GetUserCategoriesAsync(userId);

            return mapper.Map<IEnumerable<CategoryDto>>(categories);
        }

        public async Task<IEnumerable<CategoryIconDto>> GetAllIconsAsync()
        {
            IEnumerable<Icon> icons = await categoryRepository
                .GetAllIconsAsync();

            return mapper.Map<IEnumerable<CategoryIconDto>>(icons);
        }

        public async Task<CategoryDto?> GetUserCategoryByIdAsync(Guid userId, Guid categoryId)
        {
            Category? category = await categoryRepository
                .GetUserCategoryByIdAsync(userId, categoryId);

            return category == null ? null : mapper.Map<CategoryDto>(category);
        }

        public Task<bool> IsCategoryNameTakenAsync(Guid userId, CategoryType categoryType, string name, Guid? excludedCategoryId = null)
        {
            return categoryRepository
                .CategoryNameExistsAsync(userId, categoryType, name.Trim(), excludedCategoryId);
        }

        public Task<int> GetTransactionCountAsync(Guid userId, Guid categoryId)
        {
            return categoryRepository
                .CountTransactionsAsync(userId, categoryId);
        }

        public async Task<CategoryDto> CreateCategoryAsync(Guid userId, CategoryDto categoryDto)
        {
            Category category = new()
            {
                Name = categoryDto.Name.Trim(),
                CategoryType = categoryDto.CategoryType,
                IconId = categoryDto.IconId,
                OwnerId = userId
            };

            bool result;
            try
            {
                result = await categoryRepository.CreateCategoryAsync(category);
            }
            catch (DbUpdateException ex)
            {
                // e.g. the unique (OwnerId, CategoryType, Name) index when two requests race past the name check
                logger.LogError(ex, "Could not create a category for user {UserId}.", userId);
                throw new EntityPersistFailureException(CreateCategoryFailureMessage, ex);
            }

            if (!result)
            {
                throw new EntityPersistFailureException(CreateCategoryFailureMessage);
            }

            return mapper.Map<CategoryDto>(category);
        }

        public async Task CreateDefaultCategoriesAsync(Guid userId)
        {
            IEnumerable<Category> categories = DefaultCategories.All
                .Select(category => new Category
                {
                    Name = category.Name,
                    CategoryType = category.Type,
                    IconId = category.IconId,
                    OwnerId = userId
                })
                .ToArray();

            bool result;
            try
            {
                result = await categoryRepository.CreateCategoriesAsync(categories);
            }
            catch (DbUpdateException ex)
            {
                // Logged by the caller (registration continues without them).
                throw new EntityPersistFailureException(CreateCategoryFailureMessage, ex);
            }

            if (!result)
            {
                throw new EntityPersistFailureException(CreateCategoryFailureMessage);
            }
        }

        public async Task UpdateCategoryAsync(Guid userId, Guid categoryId, CategoryDto categoryDto)
        {
            bool found;
            try
            {
                found = await categoryRepository.UpdateUserCategoryAsync(
                    userId,
                    categoryId,
                    categoryDto.Name.Trim(),
                    categoryDto.CategoryType,
                    categoryDto.IconId);
            }
            catch (DbUpdateException ex)
            {
                logger.LogError(ex, "Could not update category {CategoryId} for user {UserId}.", categoryId, userId);
                throw new EntityPersistFailureException(UpdateCategoryFailureMessage, ex);
            }

            if (!found)
            {
                throw new EntityNotFoundException(CategoryNotFoundMessage);
            }
        }

        public async Task DeleteCategoryAsync(Guid userId, Guid categoryId)
        {
            if (await categoryRepository.GetUserCategoryByIdAsync(userId, categoryId) == null)
            {
                throw new EntityNotFoundException(CategoryNotFoundMessage);
            }

            // Transactions reference categories with a Restrict FK: a used category can't be removed.
            int transactionCount = await categoryRepository.CountTransactionsAsync(userId, categoryId);
            if (transactionCount > 0)
            {
                throw new CategoryInUseException(transactionCount);
            }

            bool result;
            try
            {
                result = await categoryRepository.DeleteUserCategoryAsync(userId, categoryId);
            }
            catch (DbUpdateException ex)
            {
                logger.LogError(ex, "Could not delete category {CategoryId} for user {UserId}.", categoryId, userId);
                throw new EntityPersistFailureException(DeleteCategoryFailureMessage, ex);
            }

            if (!result)
            {
                throw new EntityPersistFailureException(DeleteCategoryFailureMessage);
            }
        }
    }
}
