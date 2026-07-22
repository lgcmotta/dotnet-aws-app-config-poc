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
                        MaxRetries = configuration.GetValue<int>("Shared:MaxRetries"),
                        WelcomeMessage = configuration["Shared:WelcomeMessage"]!,
                        ReleaseAt = configuration.GetValue<DateTimeOffset>("Shared:ReleaseAt"),
                    },
                    new ProcessingOptions
                    {
                        EffectiveDate = configuration.GetValue<DateOnly>("Processing:EffectiveDate"),
                        Timeout = configuration.GetValue<TimeSpan>("Processing:Timeout"),
                        MaximumItems = configuration.GetValue<long>("Processing:MaximumItems"),
                        Regions = configuration.GetSection("Processing:Regions").Get<string[]>()!,
                    }));

            return builder;
        }
    }
}
