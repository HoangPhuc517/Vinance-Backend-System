using ExpenseAssistant.Application.DTOs.Responses.Blog;
using ExpenseAssistant.Application.Queries.Blog;

namespace ExpenseAssistant.Presentation.Controllers
{
    [Route("api/blog")]
    [ApiController]
    [Authorize]
    public class BlogController(ISender sender) : ControllerBase
    {
        [HttpPost]
        public async Task<ActionResult<Guid>> CreateBlog([FromForm] BlogRequest request)
        {
            var command = new CreateBlogCommand(request);
            Guid result = await sender.Send(command);
            return result;
        }

        [HttpPost("upload-image")]
        public async Task<ActionResult<string>> UploadBlogImage(IFormFile imageFile)
        {
            var command = new UploadBlogImageCommand(imageFile);
            string result = await sender.Send(command);
            return Ok(new { url = result });
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<GetBlogDetailResponse>> GetBlogDetail(Guid id)
        {
            var query = new BlogDetailQuery(id);
            var result = await sender.Send(query);
            return result;
        }

        [HttpGet()]
        public async Task<ActionResult<BasePaginatedList<GetListBlogResponse>>> GetListBlog([FromQuery] FilterBlogRequest request)
        {
            var query = new BlogListQuery(request);
            var result = await sender.Send(query);
            return result;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<bool>> UpdateBlog(Guid id, [FromForm] BlogRequest request)
        {
            var command = new UpdateBlogCommand(request, id);
            var result = await sender.Send(command);
            return result;
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> DeleteBlog(Guid id)
        {
            var command = new DeleteBlogCommand(id);
            var result = await sender.Send(command);
            return result;
        }
    }
}
