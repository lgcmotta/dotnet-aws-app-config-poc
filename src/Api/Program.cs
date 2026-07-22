using Api.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddSharedAwsAppConfig();
builder.Configuration.AddProcessingAwsAppConfig();

var app = builder.Build();

await app.RunAsync();
