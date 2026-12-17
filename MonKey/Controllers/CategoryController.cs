namespace MonKey.Controllers
{
    using AutoMapper;
    using Data.Models;
    using GCommon.Exceptions;
    using Microsoft.AspNetCore.Mvc;
    using Services.Core.Contracts;
    using Services.Models.Category;
    using Web.ViewModels.Category;
    using static GCommon.OutputMessages.Category;

    public class CategoryController : BaseController
    {
        private readonly ICategoryService categoryService;
        private readonly IMapper mapper;

        public CategoryController(ICategoryService categoryService, IMapper mapper)
        {
            this.categoryService = categoryService;
            this.mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            IEnumerable<CategoryDto> categoryDtos = await categoryService
                .GetUserCategoriesAsync(GetUserGuid());

            IEnumerable<CategoryViewModel> categoryViewModels = mapper
                .Map<IEnumerable<CategoryViewModel>>(categoryDtos);

            return View(categoryViewModels);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            IEnumerable<CategoryIconDto> icons = await categoryService
                .GetAllIconsAsync();

            return Json(icons);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CategoryViewModel model)
        {
            Guid userId = GetUserGuid();

            await AddCategoryValidationErrorsAsync(userId, model, excludedCategoryId: null);

            if (!ModelState.IsValid)
            {
                return BadRequestWithModelErrors();
            }

            CategoryDto categoryDto = mapper.Map<CategoryDto>(model);
            CategoryDto createdCategory;
            try
            {
                createdCategory = await categoryService
                    .CreateCategoryAsync(userId, categoryDto);
            }
            catch (EntityPersistFailureException)
            {
                ModelState.AddModelError(string.Empty, "Could not create the category. Please try again.");
                return BadRequestWithModelErrors();
            }

            return Ok(new { redirectUrl = Url.Action(nameof(Index)), categoryId = createdCategory.Id });
        }

        [HttpGet]
        public async Task<IActionResult> Edit(Guid categoryId)
        {
            if (categoryId == Guid.Empty)
            {
                return BadRequest();
            }

            CategoryDto? category = await categoryService
                .GetUserCategoryByIdAsync(GetUserGuid(), categoryId);

            if (category == null)
            {
                return NotFound();
            }

            IEnumerable<CategoryIconDto> icons = await categoryService
                .GetAllIconsAsync();

            return Json(new
            {
                category,
                icons,
                deleteUrl = Url.Action(nameof(Delete), new { categoryId })
            });
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Guid categoryId, CategoryViewModel model)
        {
            if (categoryId == Guid.Empty)
            {
                return BadRequest();
            }

            Guid userId = GetUserGuid();

            CategoryDto? existing = await categoryService
                .GetUserCategoryByIdAsync(userId, categoryId);

            if (existing == null)
            {
                return NotFound();
            }

            await AddCategoryValidationErrorsAsync(userId, model, excludedCategoryId: categoryId);

            // Income transactions must stay in income categories (and expenses in expense ones),
            // so the type is locked once the category is used.
            if (model.CategoryType != existing.CategoryType)
            {
                int transactionCount = await categoryService
                    .GetTransactionCountAsync(userId, categoryId);

                if (transactionCount > 0)
                {
                    ModelState.AddModelError(nameof(model.CategoryType), string.Format(CategoryTypeLockedMessage, transactionCount));
                }
            }

            if (!ModelState.IsValid)
            {
                return BadRequestWithModelErrors();
            }

            CategoryDto categoryDto = mapper.Map<CategoryDto>(model);
            try
            {
                await categoryService
                    .UpdateCategoryAsync(userId, categoryId, categoryDto);
            }
            catch (EntityNotFoundException)
            {
                return NotFound();
            }
            catch (EntityPersistFailureException)
            {
                ModelState.AddModelError(string.Empty, "Could not update the category. Please try again.");
                return BadRequestWithModelErrors();
            }

            return Ok(new { redirectUrl = Url.Action(nameof(Index)) });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Guid categoryId)
        {
            if (categoryId == Guid.Empty)
            {
                return BadRequest();
            }

            try
            {
                await categoryService
                    .DeleteCategoryAsync(GetUserGuid(), categoryId);
            }
            catch (EntityNotFoundException)
            {
                return NotFound();
            }
            catch (CategoryInUseException ciue)
            {
                return BadRequest(new { message = string.Format(CategoryInUseMessage, ciue.TransactionCount) });
            }
            catch (EntityPersistFailureException epfe)
            {
                return BadRequest(new { message = epfe.Message });
            }

            return Ok(new { redirectUrl = Url.Action(nameof(Index)) });
        }

        private async Task AddCategoryValidationErrorsAsync(Guid userId, CategoryViewModel model, Guid? excludedCategoryId)
        {
            if (!Enum.IsDefined(model.CategoryType))
            {
                ModelState.AddModelError(nameof(model.CategoryType), SelectCategoryTypeMessage);
            }

            IEnumerable<CategoryIconDto> icons = await categoryService
                .GetAllIconsAsync();

            if (model.IconId == Guid.Empty || icons.All(icon => icon.Id != model.IconId))
            {
                ModelState.AddModelError(nameof(model.IconId), IconNotAvailableMessage);
            }

            if (ModelState.IsValid
                && await categoryService.IsCategoryNameTakenAsync(userId, model.CategoryType, model.Name, excludedCategoryId))
            {
                string typeLabel = model.CategoryType == CategoryType.Income ? "income" : "expense";
                ModelState.AddModelError(nameof(model.Name), string.Format(CategoryNameTakenMessage, typeLabel));
            }
        }
    }
}
