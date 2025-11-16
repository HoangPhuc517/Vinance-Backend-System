using ExpenseAssistant.Domain.Bases;
using System.Linq.Expressions;

namespace ExpenseAssistant.Domain.Interfaces.Repositories
{
	public interface IGenericRepository<T> where T : class
	{
		IQueryable<T> Entities { get; }

		Task<IList<T>> GetAllAsync();
		Task<BasePaginatedList<T>> GetPagging(IQueryable<T> query, int? index, int? pageSize);
		Task<T?> GetByIdAsync(object id);
		Task InsertAsync(T obj);
		Task UpdateAsync(T obj);
		Task DeleteAsync(object id);
		Task DeleteAsync(params object[] keyValues);
		Task SaveAsync();
		Task<int> CountAsync();

		Task<T> FirstOrDefaultWithIncludesAsync(Expression<Func<T, bool>> predicate, Func<IQueryable<T>, IQueryable<T>>? includes = null);

		Task<BasePaginatedList<T>> GetPaginationWithIncludesAsync(
			string? keyword = null,
			Expression<Func<T, bool>>? predicate = null,
			Func<IQueryable<T>, IQueryable<T>>? includes = null,
			IEnumerable<Expression<Func<T, string?>>>? searchInNavigationProperties = null,
			int pageIndex = 1,
			int pageSize = 10,
			Expression<Func<T, object>>? orderBy = null,
			bool isDescending = false,
			CancellationToken cancellationToken = default
		);
	}
}
