namespace Infrastructure.DataAccessManager.EFCore.Repositories;

public class UnitOfWork(CommandContext context) : IUnitOfWork
{
    private readonly CommandContext _context = context;

    public async Task SaveAsync(CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }

    public void Save()
    {
        _context.SaveChanges();
    }
}
