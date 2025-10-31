using ExpenseAssistant.Application.DTOs.Requests.Category;
using ExpenseAssistant.Application.DTOs.Responses.Category;
using ExpenseAssistant.Application.Queries.PersonalCategorys;
using ExpenseAssistant.Domain.Enums.Category;

namespace ExpenseAssistant.Presentation.Controllers
{
    [Route("api/category")]
    [ApiController]
    public class CategoryController(ISender sender) : ControllerBase
    {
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
        public async Task<ActionResult<Guid>> CreatePersonalCategory([FromForm] CreatePersonalCategoryRequest createPersonalCategoryRequest)
        {
            var command = new CreatePersonalCategoryCommand(createPersonalCategoryRequest);
            var result = await sender.Send(command);
            return result;
        }

        [HttpGet("personal")]
        public async Task<List<CategoryLookupResponse>> GetPersonalCategories(string? searchName, CategoryType? type)
        {
            var query = new CategoriesByUserIdCurrentQuery(searchName, type);
            var result = await sender.Send(query);
            return result;
        }

        [HttpGet("personal/is-parent")]
        public async Task<List<CategoryIsParentResponse>> GetPersonalParentCategories(Guid? categoryParentId, CategoryType? type, string? searchName)
        {
            var query = new CategoryIsParentQuery(categoryParentId, type, searchName);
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
    }
}
