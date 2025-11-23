namespace ExpenseAssistant.Tests.Application.Blogs
{
    public class BlogListQueryHandlerTests : BaseTest
    {
        private static BlogListQueryHandler CreateHandler(
            DatabaseContext context,
            List<string> roles)
        {
            var userService = MockingHelper.CreateMock<IUserContextService>();
            userService.Setup(u => u.GetRoles()).Returns(roles);

            var uowMock = MockingHelper.CreateMock<IUnitOfWork>();
            uowMock.Setup(u => u.GetRepository<Blog>())
                .Returns(new GenericRepository<Blog>(context));

            var mapperMock = MockingHelper.CreateMock<IMapper>();
            mapperMock.Setup(m =>
                m.Map<BasePaginatedList<GetListBlogResponse>>(It.IsAny<BasePaginatedList<Blog>>()))
            .Returns((BasePaginatedList<Blog> src) => new BasePaginatedList<GetListBlogResponse> (
                src.Items.Select(b => new GetListBlogResponse
                {
                    Id = b.Id,
                    Title = b.Title,
                    LastUpdatedTime = b.LastUpdatedTime
                }).ToList(),
                src.TotalItems,
                src.CurrentPage,
                src.PageSize
                )
            );

            return new BlogListQueryHandler(
                userService.Object,
                uowMock.Object,
                mapperMock.Object
            );
        }

        private static DbContextOptions<DatabaseContext> GetOptions()
        {
            return new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
        }

        [Fact]
        public async Task Handle_ShouldReturnOnlyPublishedBlogs_ForMember()
        {
            var options = GetOptions();
            await using var context = new DatabaseContext(options);
            var category = DefaultCategoryFactory.CreateDefault();
            await context.DefaultCategories.AddAsync(category);

            var blogs = new List<Blog>
            {
                BlogFactory.CreateDefault(category.Id, true),
                BlogFactory.CreateDefault(category.Id, false)
            };
            await context.Blogs.AddRangeAsync(blogs);
            await context.SaveChangesAsync();

            var handler = CreateHandler(context, new List<string> { "Member" });

            var query = new BlogListQuery(new FilterBlogRequest
            {
                PageIndex = 1,
                PageSize = 10
            });

            var result = await handler.Handle(query, CancellationToken.None);

            Assert.Single(result.Items);
        }

        [Fact]
        public async Task Handle_ShouldFilterByPublishStatus_ForAdmin()
        {
            var options = GetOptions();
            await using var context = new DatabaseContext(options);

            var category = DefaultCategoryFactory.CreateDefault();
            await context.DefaultCategories.AddAsync(category);

            var blogs = new List<Blog>
            {
                BlogFactory.CreateDefault(category.Id, true),
                BlogFactory.CreateDefault(category.Id, false)
            };
            await context.Blogs.AddRangeAsync(blogs);
            await context.SaveChangesAsync();

            var handler = CreateHandler(context, new List<string> { "Admin" });

            var query = new BlogListQuery(new FilterBlogRequest
            {
                Status = BlogFilter.Private,
                PageIndex = 1,
                PageSize = 10
            });

            var result = await handler.Handle(query, CancellationToken.None);

            Assert.Single(result.Items);
        }

        [Fact]
        public async Task Handle_ShouldFilterByCategory()
        {
            var options = GetOptions();
            await using var context = new DatabaseContext(options);

            var categories = new List<DefaultCategory>()
            {
                DefaultCategoryFactory.CreateDefault(),
                DefaultCategoryFactory.CreateExpense("Ăn uống"),
            };
            await context.DefaultCategories.AddRangeAsync(categories);

            var blogs = new List<Blog>
            {
                BlogFactory.CreateDefault(categories[0].Id, true),
                BlogFactory.CreateDefault(categories[0].Id, true),
                BlogFactory.CreateDefault(categories[^1].Id, true)
            };
            await context.Blogs.AddRangeAsync(blogs);
            await context.SaveChangesAsync();

            var handler = CreateHandler(context, new List<string> { "Member" });

            var query = new BlogListQuery(new FilterBlogRequest
            {
                CategoryId = categories[0].Id,
                PageIndex = 1,
                PageSize = 10
            });

            var result = await handler.Handle(query, CancellationToken.None);

            Assert.Equal(2, result.Items.Count);
        }

        [Fact]
        public async Task Handle_ShouldFilterBySearchKeyword()
        {
            var options = GetOptions();
            await using var context = new DatabaseContext(options);
            var category = DefaultCategoryFactory.CreateDefault();
            await context.DefaultCategories.AddAsync(category);

            var blogs = new List<Blog>
            {
                BlogFactory.CreateWithTitle("Learn C#", category.Id, true),
                BlogFactory.CreateWithTitle("Python Tips", category.Id, true),
                BlogFactory.CreateWithTitle("C# Best Practices", category.Id, true)
            };

            await context.Blogs.AddRangeAsync(blogs);
            await context.SaveChangesAsync();

            var handler = CreateHandler(context, new List<string> { "Member" });

            var query = new BlogListQuery(new FilterBlogRequest
            {
                Search = "C#",
                PageIndex = 1,
                PageSize = 10
            });

            var result = await handler.Handle(query, CancellationToken.None);

            Assert.Equal(2, result.Items.Count);
        }

        [Fact]
        public async Task Handle_ShouldFilterByDateRange()
        {
            var options = GetOptions();
            await using var context = new DatabaseContext(options);
            var category = DefaultCategoryFactory.CreateDefault();
            await context.DefaultCategories.AddAsync(category);

            var blogs = new List<Blog>
            {
                BlogFactory.CreateDefault(category.Id, true),
                BlogFactory.CreateDefault(category.Id, true),
                BlogFactory.CreateDefault(category.Id, true)
            };

            var now = DateTimeOffset.UtcNow;
            blogs[0].LastUpdatedTime = now.AddDays(-10);
            blogs[1].LastUpdatedTime = now.AddDays(-2);
            blogs[2].LastUpdatedTime = now;

            await context.Blogs.AddRangeAsync(blogs);
            await context.SaveChangesAsync();

            var handler = CreateHandler(context, new List<string> { "Member" });

            var query = new BlogListQuery(new FilterBlogRequest
            {
                StartDate = DateTime.UtcNow.AddHours(7).AddDays(-3).ToString("dd/MM/yyyy"),
                EndDate = DateTime.UtcNow.AddHours(7).ToString("dd/MM/yyyy"),
                PageIndex = 1,
                PageSize = 10
            });

            var result = await handler.Handle(query, CancellationToken.None);

            Assert.Equal(2, result.Items.Count);
        }

        [Fact]
        public async Task Handle_ShouldSortAscending()
        {
            var options = GetOptions();
            await using var context = new DatabaseContext(options);

            var category = DefaultCategoryFactory.CreateDefault();
            await context.DefaultCategories.AddAsync(category);

            var blogs = new List<Blog>
            {
                BlogFactory.CreateDefault(category.Id, true),
                BlogFactory.CreateDefault(category.Id, true),
                BlogFactory.CreateDefault(category.Id, true)
            };

            blogs[0].Title = "C";
            blogs[1].Title = "A";
            blogs[2].Title = "B";
            blogs[0].LastUpdatedTime = DateTimeOffset.UtcNow.AddDays(-1);
            blogs[1].LastUpdatedTime = DateTimeOffset.UtcNow.AddDays(-3);
            blogs[2].LastUpdatedTime = DateTimeOffset.UtcNow.AddDays(-2);

            await context.Blogs.AddRangeAsync(blogs);
            await context.SaveChangesAsync();

            var handler = CreateHandler(context, new List<string> { "Member" });

            var query = new BlogListQuery(new FilterBlogRequest
            {
                IsAscending = true,
                PageIndex = 1,
                PageSize = 10
            });

            var result = await handler.Handle(query, CancellationToken.None);

            Assert.Equal(new[] { "A", "B", "C" }, result.Items.Select(i => i.Title));
        }

        [Fact]
        public async Task Handle_ShouldSortDescending()
        {
            var options = GetOptions();
            await using var context = new DatabaseContext(options);
            var category = DefaultCategoryFactory.CreateDefault();
            await context.DefaultCategories.AddAsync(category);

            var blogs = new List<Blog>
            {
                BlogFactory.CreateDefault(category.Id, true),
                BlogFactory.CreateDefault(category.Id, true),
                BlogFactory.CreateDefault(category.Id, true)
            };

            blogs[0].Title = "A";
            blogs[1].Title = "B";
            blogs[2].Title = "C";
            blogs[0].LastUpdatedTime = DateTimeOffset.UtcNow.AddDays(-3);
            blogs[1].LastUpdatedTime = DateTimeOffset.UtcNow.AddDays(-2);
            blogs[2].LastUpdatedTime = DateTimeOffset.UtcNow.AddDays(-1);

            await context.Blogs.AddRangeAsync(blogs);
            await context.SaveChangesAsync();

            var handler = CreateHandler(context, new List<string> { "Member" });

            var query = new BlogListQuery(new FilterBlogRequest
            {
                IsAscending = false,
                PageIndex = 1,
                PageSize = 10
            });

            var result = await handler.Handle(query, CancellationToken.None);

            Assert.Equal(new[] { "C", "B", "A" }, result.Items.Select(i => i.Title));
        }
    }
}
