namespace Application.Common.Repositories;

public interface IEntityDbSet
{
    public DbSet<Company> Company { get; set; }
}

