namespace Infrastructure.DataAccessManager.EFCore.Contexts;

public class DataContext(DbContextOptions<DataContext> options) : DbContext(options), IEntityDbSet
{
    public DbSet<Company> Company { get; set; } = null!;
   
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new CompanyConfiguration());
        base.OnModelCreating(modelBuilder);
    }
}


