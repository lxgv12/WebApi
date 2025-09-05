namespace Application.Common.Behaviors;

public class LoggingBehaviour<TRequest, TResponse>(ILogger<TRequest> logger) : IPipelineBehavior<TRequest, TResponse> where TRequest : notnull
{
    private readonly ILogger<TRequest> _logger = logger;

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;

        try
        {
            _logger.LogInformation($"Try executing {requestName} at {DateTime.UtcNow}");

            return await next(cancellationToken);
        }
        catch (Exception ex)
        {

            _logger.LogError(ex, $"Error executing {requestName} at {DateTime.UtcNow}");

            throw;
        }
    }
}

