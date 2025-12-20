namespace ExpenseAssistant.Application.Queries.DefaultCategorys
{
    public class DefaultCategoryQuery : IRequest<BasePaginatedList<DefaultCategoryResponse>>
    {
        public GetDefaultCategoryListRequest request { get; set; }
        public DefaultCategoryQuery(GetDefaultCategoryListRequest request)
        {
            this.request = request;
        }
    }
}
