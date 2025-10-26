namespace Persistence.Repositories
{
	public class UnitOfWork(StoreDbContext _dbContext) : IUnitOfWork
	{
		private readonly Dictionary<string, object> repositories = [];
		public IGenericRepository<TEntity, TKey> GetRepository<TEntity, TKey>() where TEntity : BaseEntity<TKey>
		{
			var typeName = typeof(TEntity).Name;
			if (repositories.TryGetValue(typeName, out object? value))
				return (IGenericRepository<TEntity, TKey>)value;
			var Repo = new GenericRepository<TEntity, TKey>(_dbContext);
			repositories[typeName] = Repo;
			return Repo;
		}

		public async Task<int> SaveChangesAsync() => 
			await _dbContext.SaveChangesAsync();
		
	}
}
