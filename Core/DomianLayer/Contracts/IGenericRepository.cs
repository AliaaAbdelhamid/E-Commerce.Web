namespace DomainLayer.Contracts
{
	public interface IGenericRepository<TEntity, TKey> where TEntity : BaseEntity<TKey>
	{
		Task<int> CountAsync(ISpecifications<TEntity, TKey> specifications);
		Task AddAsync(TEntity entity);
		void Update(TEntity entity);
		void Remove(TEntity entity);
		Task<TEntity?> GetByIdAsync(TKey id);
		Task<IEnumerable<TEntity>> GetAllAsync();

		#region With Specifications 
		Task<TEntity?> GetByIdAsync(ISpecifications<TEntity, TKey> specifications);
		Task<IEnumerable<TEntity>> GetAllAsync(ISpecifications<TEntity, TKey> specifications); 
		#endregion
	}
}
