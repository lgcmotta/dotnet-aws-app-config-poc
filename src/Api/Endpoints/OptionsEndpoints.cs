using Api.Options;

using Microsoft.Extensions.Options;

namespace Api.Endpoints;

internal static class OptionsEndpoints
{
    extension(IEndpointRouteBuilder builder)
    {
        internal IEndpointRouteBuilder MapGetOptions()
        {
            builder.MapGet("/options", (
                    IOptions<SharedOptions> application,
                    IOptions<ProcessingOptions> processing
                ) => new ConfigurationResponse(application.Value, processing.Value))
                .WithName("get-options")
                .WithDisplayName("Get Configuration with IOptions")
                .WithSummary("Get Configuration with IOptions")
                .WithTags("options")
                .WithDescription(
                    """
                    Reads AWS AppConfig values through IOptions<T>.
                    IOptions<T> is registered as a singleton, can be injected into any service lifetime,
                    and doesn't read configuration changes after the application starts.
                    """
                );
            return builder;
        }

        internal IEndpointRouteBuilder MapGetOptionsSnapshot()
        {
            builder.MapGet("/options-snapshot", (
                    IOptionsSnapshot<SharedOptions> application,
                    IOptionsSnapshot<ProcessingOptions> processing
                ) => new ConfigurationResponse(application.Value, processing.Value))
                .WithName("get-options-snapshot")
                .WithDisplayName("Get Configuration with IOptionsSnapshot")
                .WithSummary("Get Configuration with IOptionsSnapshot")
                .WithTags("options")
                .WithDescription(
                    """
                    Reads AWS AppConfig values through IOptionsSnapshot<T>.
                    IOptionsSnapshot<T> is scoped, recomputes options once per request when accessed,
                    caches them for that request, and reads provider updates on subsequent requests.
                    It can't be injected into singleton services.
                    """
                );
            return builder;
        }

        internal IEndpointRouteBuilder MapGetOptionsMonitor()
        {
            builder.MapGet("/options-monitor", (
                    IOptionsMonitor<SharedOptions> application,
                    IOptionsMonitor<ProcessingOptions> processing
                ) => new ConfigurationResponse(application.CurrentValue, processing.CurrentValue))
                .WithName("get-options-monitor")
                .WithDisplayName("Get Configuration with IOptionsMonitor")
                .WithSummary("Get Configuration with IOptionsMonitor")
                .WithTags("options")
                .WithDescription(
                    """
                    Reads AWS AppConfig values through IOptionsMonitor<T>.
                    IOptionsMonitor<T> is registered as a singleton, can be injected into any service lifetime,
                    and exposes updated reloadable configuration through CurrentValue.
                    It also supports change notifications and named options.
                    """
                );
            return builder;
        }
    }
}
