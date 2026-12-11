namespace MonKey.Services.Core
{
    using AutoMapper;
    using Contracts;
    using Data.Models;
    using Data.Repository;
    using Data.Repository.Contracts;
    using static GCommon.OutputMessages.Category;
    using GCommon.Exceptions;
    using Models.Category;

    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository categoryRepository;
        private readonly IMapper mapper;

        public CategoryService(ICategoryRepository categoryRepository, IMapper mapper)
        {
            this.categoryRepository = categoryRepository;
            this.mapper = mapper;
        }


        public async Task<IEnumerable<CategoryDto>> GetAllCategoriesAsync()
        {
            IEnumerable<Category> categories = await categoryRepository
                .GetAllCategoriesAsync();

            IEnumerable<CategoryDto> categoryDtos = mapper
                .Map<IEnumerable<CategoryDto>>(categories);

            return categoryDtos;
        }

        public async Task<IEnumerable<CategoryIconDto>> GetAllIconsAsync()
        {
            IEnumerable<Icon> icons = await categoryRepository
                .GetAllIconsAsync();

            IEnumerable<CategoryIconDto> categoryIconDtos = mapper
                .Map<IEnumerable<CategoryIconDto>>(icons);
            
            return categoryIconDtos;
        }

        public async Task<CategoryDto?> GetCategoryByIdAsync(Guid categoryId)
        {
            Category? category = await categoryRepository.GetCategoryByIdAsync(categoryId);
            return category == null ? null : mapper.Map<CategoryDto>(category);
        }

        public async Task<CategoryDto> CreateCategoryAsync(CategoryDto categoryDto)
        {
            Category category = mapper
                .Map<Category>(categoryDto);

            bool result = await categoryRepository.CreateCategoryAsync(category);
            if (!result)
            {
                throw new EntityPersistFailureException(CreateCategoryFailureMessage);
            }

            return mapper.Map<CategoryDto>(category);
        }

        public async Task UpdateCategoryAsync(Guid categoryId, CategoryDto categoryDto)
        {
            Category category = mapper.Map<Category>(categoryDto);
            category.Id = categoryId;

            bool result = await categoryRepository.UpdateCategoryAsync(category);
            if (!result)
            {
                throw new EntityPersistFailureException(UpdateCategoryFailureMessage);
            }
        }

        public async Task DeleteCategoryAsync(Guid categoryId)
        {
            Category? category = await categoryRepository.GetCategoryByIdAsync(categoryId);
            if (category == null)
            {
                throw new EntityNotFoundException(CategoryNotFoundMessage);
            }

            bool result = await categoryRepository.DeleteCategoryAsync(category);
            if (!result)
            {
                throw new EntityPersistFailureException(DeleteCategoryFailureMessage);
            }
        }
    }
}
