namespace MonKey.Controllers
{
    using AutoMapper;
    using GCommon.Exceptions;
    using Microsoft.AspNetCore.Mvc;
    using Services.Core.Contracts;
    using Services.Models.Category;
    using Web.ViewModels.Category;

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
                .GetAllCategoriesAsync();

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
            if (!Enum.IsDefined(model.CategoryType))
            {
                ModelState.AddModelError(nameof(model.CategoryType), "Select a category type.");
            }

            IEnumerable<CategoryIconDto> icons = await categoryService
                .GetAllIconsAsync();

            if (model.IconId == Guid.Empty || icons.All(icon => icon.Id != model.IconId))
            {
                ModelState.AddModelError(nameof(model.IconId), "Select an available icon.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(new
                {
                    errors = ModelState
                        .Where(entry => entry.Value?.Errors.Count > 0)
                        .ToDictionary(
                            entry => entry.Key,
                            entry => entry.Value!.Errors.Select(error => error.ErrorMessage).ToArray()),
                });
            }

            CategoryDto categoryDto = mapper
                .Map<CategoryDto>(model);
            CategoryDto createdCategory;
            try
            {
                createdCategory = await categoryService
                    .CreateCategoryAsync(categoryDto);
            }
            catch (EntityPersistFailureException)
            {
                ModelState.AddModelError(string.Empty, "Could not create the category. Please try again.");
                return BadRequest(new
                {
                    errors = ModelState
                        .Where(entry => entry.Value?.Errors.Count > 0)
                        .ToDictionary(
                            entry => entry.Key,
                            entry => entry.Value!.Errors.Select(error => error.ErrorMessage).ToArray())
                });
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
                .GetCategoryByIdAsync(categoryId);
            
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

            if (await categoryService.GetCategoryByIdAsync(categoryId) == null)
            {
                return NotFound();
            }

            if (!Enum.IsDefined(model.CategoryType))
            {
                ModelState.AddModelError(nameof(model.CategoryType), "Select a category type.");
            }

            IEnumerable<CategoryIconDto> icons = await categoryService.GetAllIconsAsync();
            if (model.IconId == Guid.Empty || icons.All(icon => icon.Id != model.IconId))
            {
                ModelState.AddModelError(nameof(model.IconId), "Select an available icon.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(new
                {
                    errors = ModelState
                        .Where(entry => entry.Value?.Errors.Count > 0)
                        .ToDictionary(
                            entry => entry.Key,
                            entry => entry.Value!.Errors.Select(error => error.ErrorMessage).ToArray()),
                });
            }

            CategoryDto categoryDto = mapper.Map<CategoryDto>(model);
            try
            {
                await categoryService
                    .UpdateCategoryAsync(categoryId, categoryDto);
            }
            catch (EntityPersistFailureException)
            {
                ModelState.AddModelError(string.Empty, "Could not update the category. Please try again.");
                
                return BadRequest(new
                {
                    errors = ModelState
                        .Where(entry => entry.Value?.Errors.Count > 0)
                        .ToDictionary(
                            entry => entry.Key,
                            entry => entry.Value!.Errors.Select(error => error.ErrorMessage).ToArray())
                });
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
                    .DeleteCategoryAsync(categoryId);
            }
            catch (EntityNotFoundException)
            {
                return NotFound();
            }
            catch (EntityPersistFailureException epfe)
            {
                return BadRequest(new { message = epfe.Message });
            }

            return Ok(new { redirectUrl = Url.Action(nameof(Index)) });
        }
    }
}
