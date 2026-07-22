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
                ) => new ConfigurationResponse(application.Value, processing.Value));
            return builder;
        }

        internal IEndpointRouteBuilder MapGetOptionsSnapshot()
        {
            builder.MapGet("/options-snapshot", (
                    IOptionsSnapshot<SharedOptions> application,
                    IOptionsSnapshot<ProcessingOptions> processing
                ) => new ConfigurationResponse(application.Value, processing.Value));
            return builder;
        }

        internal IEndpointRouteBuilder MapGetOptionsMonitor()
        {
            builder.MapGet("/options-monitor", (
                    IOptionsMonitor<SharedOptions> application,
                    IOptionsMonitor<ProcessingOptions> processing
                ) => new ConfigurationResponse(application.CurrentValue, processing.CurrentValue));
            return builder;
        }
    }
}
