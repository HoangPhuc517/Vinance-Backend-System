namespace ExpenseAssistant.Infrastructure.Persistence
{
	internal class ParameterReplacer : ExpressionVisitor
    {
        private readonly ParameterExpression _oldParameter;
        private readonly ParameterExpression _newParameter;

        public ParameterReplacer(ParameterExpression oldParameter, ParameterExpression newParameter)
        {
            _oldParameter = oldParameter;
            _newParameter = newParameter;
        }

        protected override Expression VisitParameter(ParameterExpression node)
        {
            return node == _oldParameter ? _newParameter : base.VisitParameter(node);
        }
    }

    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        protected readonly DatabaseContext _context;
        protected readonly DbSet<T> _dbSet;
        public GenericRepository(DatabaseContext dbContext)
        {
            _context = dbContext;
            _dbSet = _context.Set<T>();
        }
        public IQueryable<T> Entities => _context.Set<T>();


        public async Task DeleteAsync(params object[] keyValues)
        {
            T entity = await _dbSet.FindAsync(keyValues) ?? throw new Exception("Entity not found.");
            _dbSet.Remove(entity);
        }

        public async Task DeleteAsync(object id)
        {
            T entity = await _dbSet.FindAsync(id) ?? throw new Exception();
            _dbSet.Remove(entity);
        }
        public async Task<IList<T>> GetAllAsync()
        {
            return await _dbSet.ToListAsync();
        }

        public async Task<T?> GetByIdAsync(object id)
        {
            return await _dbSet.FindAsync(id);
        }

        public async Task<BasePaginatedList<T>> GetPagging(IQueryable<T> query, int? index, int? pageSize)
        {
            query = query.AsNoTracking();
            int count = await query.CountAsync();
            int pageIndex = (index > 0 ? index : 1) ?? 1;
            int pageSizeValue = (pageSize > 0 ? pageSize : 6) ?? 6;

            List<T> items = await query
                .Skip((pageIndex - 1) * pageSizeValue)
                .Take(pageSizeValue)
                .ToListAsync();
            return new BasePaginatedList<T>(items, count, index, pageSize);
        }

        public async Task InsertAsync(T obj)
        {
            await _dbSet.AddAsync(obj);
        }

        public async Task SaveAsync()
        {
            var check = await _context.SaveChangesAsync();
            if (check == 0)
            {
                throw new Exception("Don't SaveChange!!!");
            }
        }

        public Task UpdateAsync(T obj)
        {
            return Task.FromResult(_dbSet.Update(obj));
        }

        public async Task<int> CountAsync()
        {
            return await _context.Set<T>().CountAsync();
        }

        public async Task<T> FirstOrDefaultWithIncludesAsync(
           Expression<Func<T, bool>> predicate,
           Func<IQueryable<T>, IQueryable<T>>? includes = null
       )
        {
            IQueryable<T> query = _dbSet;
            query = query.Where(predicate);

            if (includes != null)
            {
                query = includes(query);
            }

            return await query.FirstOrDefaultAsync();
        }

        public async Task<BasePaginatedList<T>> GetPaginationWithIncludesAsync(
             string? keyword = null,
            Expression<Func<T, bool>>? predicate = null,
            Func<IQueryable<T>, IQueryable<T>>? includes = null,
            IEnumerable<Expression<Func<T, string?>>>? searchInNavigationProperties = null,
            int pageIndex = 1,
            int pageSize = 10,
            Expression<Func<T, object>>? orderBy = null,
            bool isDescending = false,
            CancellationToken cancellationToken = default
        )
        {
            IQueryable<T> query = _dbSet;

            if (predicate != null)
                query = query.Where(predicate);

            if (includes != null)
                query = includes(query);

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var parameter = Expression.Parameter(typeof(T), "x");
                Expression? combined = null;

                var keywordLower = keyword.ToLower();
                var keywordExpr = Expression.Constant(keywordLower);
                var toLowerMethod = typeof(string).GetMethod(nameof(string.ToLower), Type.EmptyTypes)!;
                var containsMethod = typeof(string).GetMethod(nameof(string.Contains), new[] { typeof(string) })!;

                var properties = typeof(T).GetProperties()
                    .Where(p => p.PropertyType == typeof(string))
                    .ToList();

                foreach (var prop in properties)
                {
                    var propertyAccess = Expression.Property(parameter, prop);
                    var nullCheck = Expression.NotEqual(propertyAccess, Expression.Constant(null));
                    var toLowerExpr = Expression.Call(propertyAccess, toLowerMethod);
                    var containsExpr = Expression.Call(toLowerExpr, containsMethod, keywordExpr);
                    var finalExpr = Expression.AndAlso(nullCheck, containsExpr);

                    combined = combined == null ? finalExpr : Expression.OrElse(combined, finalExpr);
                }

                if (searchInNavigationProperties != null)
                {
                    foreach (var navPropExpr in searchInNavigationProperties)
                    {
                        var visitor = new ParameterReplacer(navPropExpr.Parameters[0], parameter);
                        var replacedBody = visitor.Visit(navPropExpr.Body);
                        
                        var nullCheck = Expression.NotEqual(replacedBody, Expression.Constant(null));
                        var toLowerExpr = Expression.Call(replacedBody, toLowerMethod);
                        var containsExpr = Expression.Call(toLowerExpr, containsMethod, keywordExpr);
                        var finalExpr = Expression.AndAlso(nullCheck, containsExpr);

                        combined = combined == null ? finalExpr : Expression.OrElse(combined, finalExpr);
                    }
                }

                if (combined != null)
                {
                    var lambda = Expression.Lambda<Func<T, bool>>(combined, parameter);
                    query = query.Where(lambda);
                }
            }

            var totalCount = await query.CountAsync();

            if (orderBy != null)
            {
                query = isDescending ? query.OrderByDescending(orderBy) : query.OrderBy(orderBy);
            }

            var skip = (pageIndex - 1) * pageSize;
            var items = await query
                .Skip(skip)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return new BasePaginatedList<T>(items, totalCount, pageIndex, pageSize);
        }

    }
}
