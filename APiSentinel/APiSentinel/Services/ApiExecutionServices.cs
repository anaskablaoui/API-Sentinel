using APiSentinel.Models;

namespace APiSentinel.Services;

public interface IApiExecutionService
{
    Task<ExecutionResult?> ExecuteAsync(ApiRequest request, CancellationToken cancellationToken = default);
}

public interface IOpenApiImportService
{
    Task<IReadOnlyCollection<EndpointInput>> ImportAsync(Stream specification, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<EndpointInput>> ImportFromUrlAsync(Uri specificationUrl, CancellationToken cancellationToken = default);
}

public sealed record EndpointInput(string Path, string Method);
