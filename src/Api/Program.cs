using Api.Endpoints;
using Api.Extensions;
using Api.Options;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddSharedAwsAppConfig();
builder.Configuration.AddProcessingAwsAppConfig();

builder.Services.Configure<SharedOptions>(builder.Configuration.GetSection("Shared"));
builder.Services.Configure<ProcessingOptions>(builder.Configuration.GetSection("Processing"));

var app = builder.Build();

app.MapGetConfiguration();
app.MapGetOptions();
app.MapGetOptionsSnapshot();
app.MapGetOptionsMonitor();

await app.RunAsync();
