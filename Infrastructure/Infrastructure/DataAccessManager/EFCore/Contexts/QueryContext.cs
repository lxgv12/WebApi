namespace Infrastructure.DataAccessManager.EFCore.Contexts;

public class QueryContext(DbContextOptions<DataContext> options) : DataContext(options), IQueryContext
{
    public new IQueryable<T> Set<T>() where T : class
    {
        return base.Set<T>();
    }
}
