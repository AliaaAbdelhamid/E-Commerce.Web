namespace Persistence.Repositories
{
	static class SpecificationEvaluator
	{
		public static IQueryable<TEntity> CreateQuery<TEntity, TKey>(IQueryable<TEntity> InputQuery , ISpecifications<TEntity , TKey>  specifications)
			where TEntity : BaseEntity<TKey>
		{
			var Query = InputQuery;
			if(specifications.Criteria is not null)
			{
				Query = Query.Where(specifications.Criteria);
			}
			if(specifications.OrderBy is not null)
			{
				Query = Query.OrderBy(specifications.OrderBy);
			}
			if (specifications.OrderByDescending is not null)
			{
				Query = Query.OrderByDescending(specifications.OrderByDescending);
			}
			if (specifications.IncludeExpressions is not null && specifications.IncludeExpressions.Count() > 0)
			{
				Query = specifications.IncludeExpressions.Aggregate(Query, (CurrentQuery, inclue) => CurrentQuery.Include(inclue));
			}
			if(specifications.IsPaginated)
			{
				Query = Query.Skip(specifications.Skip).Take(specifications.Take);
			}
			return Query;
		}
	}
}
