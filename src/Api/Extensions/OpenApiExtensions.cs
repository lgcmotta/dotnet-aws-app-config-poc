using Microsoft.AspNetCore.OpenApi;

namespace Api.Extensions;

internal static class OpenApiExtensions
{
    extension(OpenApiOptions options)
    {
        internal OpenApiOptions AddOpenApiInfoTransformer()
        {
            options.AddDocumentTransformer((document, _, _) =>
            {
                document.Info.Title = "AWS AppConfig PoC API";
                document.Info.Description =
                    """
                    Demonstrates loading multiple AWS AppConfig profiles into .NET
                    configuration and comparing IConfiguration with the IOptions interfaces.
                    """;

                return Task.CompletedTask;
            });

            return options;
        }
    }
}