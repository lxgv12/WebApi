namespace Infrastructure.DataAccessManager.EFCore.Contexts;
public class CommandContext(DbContextOptions<DataContext> options) : DataContext(options), ICommandContext
{
}

