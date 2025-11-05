namespace ExpenseAssistant.Application.Commands.Blog
{
    public class DeleteBlogCommand(Guid id) : IRequest<bool>
    {
        public Guid Id => id;
    }
}
