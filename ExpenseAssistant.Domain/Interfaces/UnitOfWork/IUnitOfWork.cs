using ExpenseAssistant.Domain.Interfaces.Repositories;

namespace ExpenseAssistant.Domain.Interfaces.UnitOfWork
{
	public interface IUnitOfWork : IDisposable
	{
		IGenericRepository<T> GetRepository<T>() where T : class;
		void Save();
		Task SaveAsync();
		void BeginTransaction();
		void CommitTransaction();
		void RollBack();
	}
}
