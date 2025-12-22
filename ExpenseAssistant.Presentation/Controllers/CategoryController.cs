using ExpenseAssistant.Application.Handlers.PersonalCategorys;
using ExpenseAssistant.Domain.Enums.Feature;
using ExpenseAssistant.Presentation.Attributes;

namespace ExpenseAssistant.Presentation.Controllers
{
    [Authorize]
    [Route("api/category")]
    [ApiController]
    public class CategoryController(ISender sender) : ControllerBase
    {
        [Authorize(Roles = "Admin")]
        [HttpPost("default")]
        public async Task<ActionResult<Guid>> CreateDefaultCategory([FromForm] CreateDefaultCategoryRequest createDefaultCategoryRequest)
        {
            var command = new CreateDefaultCategoryCommand(createDefaultCategoryRequest);
            var result = await sender.Send(command);
            return result;
        }


        [HttpPatch("default{id}")]
        public async Task<ActionResult<bool>> UpdateDefaultCategory(Guid id, [FromForm] UpdateCategoryRequest updateRequest)
        {
            var command = new UpdateDefaultCategoryCommand(id, updateRequest);
            var result = await sender.Send(command);
            return result;
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("default/{id}")]
        public async Task<ActionResult<bool>> DeleteDefaultCategory(Guid id)
        {
            var command = new DeleteDefaultCategoryCommand(id);
            var result = await sender.Send(command);
            return result;
        }

        [HttpGet("default")]
        public async Task<ActionResult<BasePaginatedList<DefaultCategoryResponse>>> GetDefaultCategories([FromQuery] GetDefaultCategoryListRequest request)
        {
            var query = new DefaultCategoryQuery(request);
            var result = await sender.Send(query);
            return result;
        }

        [HttpPost("personal")]
        [RequireFeature(FeatureType.CategoryLimit)]
        public async Task<ActionResult<Guid>> CreatePersonalCategory([FromForm] CreatePersonalCategoryRequest createPersonalCategoryRequest)
        {
            var command = new CreatePersonalCategoryCommand(createPersonalCategoryRequest);
            var result = await sender.Send(command);
            return result;
        }

        [HttpGet()]
        public async Task<List<CategoryIsParentResponse>> GetPersonalParentCategories(Guid? categoryParentId, GetCateType? type, string? searchName, bool? isOrderByTime)
        {
            var query = new CategoryIsParentQuery(categoryParentId, type, searchName, isOrderByTime);
            var result = await sender.Send(query);
            return result;
        }

        [HttpPatch("personal/{id}")]
        public async Task<ActionResult<bool>> UpdatePersonalCategory(Guid id, [FromForm] UpdateCategoryRequest request)
        {
            var command = new UpdatePersonalCategoryCommand(id, request);
            var result = await sender.Send(command);
            return result;
        }

        [HttpDelete("personal/{id}")]
        public async Task<ActionResult<bool>> DeletePersonalCategory(Guid id)
        {
            var command = new DeletePersonalCategoryCommand(id);
            var result = await sender.Send(command);
            return result;
        }

        [HttpGet("bubbles")]
        public async Task<ActionResult<Dictionary<string, List<CategoryIsParentResponse>>>> GetCategoryBubbles(string? search)
        {
            var query = new CategoriesForBubblesQuery(search);
            var result = await sender.Send(query);
            return result;
        }
    }
}
