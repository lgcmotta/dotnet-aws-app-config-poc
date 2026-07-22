using Api.Endpoints;
using Api.Extensions;
using Api.Options;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddSharedAwsAppConfig();
builder.Configuration.AddProcessingAwsAppConfig();

builder.Services.Configure<SharedOptions>(builder.Configuration.GetSection("Shared"));
builder.Services.Configure<ProcessingOptions>(builder.Configuration.GetSection("Processing"));
builder.Services.AddOpenApi(options => options.AddOpenApiInfoTransformer());

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(options =>
    {
        options.WithTheme(ScalarTheme.DeepSpace)
            .WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient)
            .WithOpenApiRoutePattern("/openapi/{documentName}.json")
            .WithTitle("AWS AppConfig PoC API")
            .ExpandAllTags();
    });
}

app.MapGetConfiguration();
app.MapGetOptions();
app.MapGetOptionsSnapshot();
app.MapGetOptionsMonitor();

await app.RunAsync();