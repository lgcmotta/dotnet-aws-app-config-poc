using Api.Options;

namespace Api.Endpoints;

internal static class ConfigurationEndpoints
{
    extension(IEndpointRouteBuilder builder)
    {
        internal IEndpointRouteBuilder MapGetConfiguration()
        {
            builder.MapGet("/configuration", (IConfiguration configuration) =>
                new ConfigurationResponse(
                    new SharedOptions
                    {
                        MaxRetries = configuration.GetValue<int>("MaxRetries"),
                        WelcomeMessage = configuration["WelcomeMessage"]!,
                        ReleaseAt = configuration.GetValue<DateTimeOffset>("ReleaseAt"),
                    },
                    new ProcessingOptions
                    {
                        EffectiveDate = configuration.GetValue<DateOnly>("EffectiveDate"),
                        Timeout = configuration.GetValue<TimeSpan>("Timeout"),
                        MaximumItems = configuration.GetValue<long>("MaximumItems"),
                        Regions = configuration.GetSection("Regions").Get<string[]>()!,
                    }))
                .WithName("get-configuration")
                .WithDisplayName("Get Configuration")
                .WithSummary("Get Configuration")
                .WithTags("configuration")
                .WithDescription(
                    """
                    Reads the current AWS AppConfig values directly through IConfiguration.
                    IConfiguration reflects updated values after the AppConfig provider reloads.
                    Consumers must access individual values using string keys or bind configuration sections to strongly typed objects.
                    """
                );

            return builder;
        }
    }
}