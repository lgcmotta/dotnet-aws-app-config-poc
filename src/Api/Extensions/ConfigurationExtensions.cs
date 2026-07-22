using Amazon;
using Amazon.Extensions.NETCore.Setup;

namespace Api.Extensions;

internal static class ConfigurationExtensions
{
    extension(ConfigurationManager configuration)
    {
        internal ConfigurationManager AddSharedAwsAppConfig()
        {
            AWSOptions options = new()
            {
                Profile = configuration["AWS_PROFILE"],
                Region = RegionEndpoint.GetBySystemName(configuration["AWS_REGION"]),
                SessionRoleArn = configuration["AWS_APP_CONFIG_SHARED_ROLE_ARN"],
                SessionName = "dotnet-poc-local",
            };

            configuration.AddAppConfig(
                applicationId: configuration["AWS_APP_CONFIG_APPLICATION_ID"],
                environmentId: configuration["AWS_APP_CONFIG_ENVIRONMENT_ID"],
                configProfileId: configuration["AWS_APP_CONFIG_SHARED_PROFILE_ID"],
                awsOptions: options,
                optional: false,
                reloadAfter: configuration.GetValue<TimeSpan>("AWS_APP_CONFIG_SHARED_RELOAD")
            );

            return configuration;
        }

        internal ConfigurationManager AddProcessingAwsAppConfig()
        {
            AWSOptions options = new()
            {
                Profile = configuration["AWS_PROFILE"],
                Region = RegionEndpoint.GetBySystemName(configuration["AWS_REGION"]),
                SessionRoleArn = configuration["AWS_APP_CONFIG_PROCESSING_ROLE_ARN"],
                SessionName = "dotnet-poc-local",
            };

            configuration.AddAppConfig(
                applicationId: configuration["AWS_APP_CONFIG_APPLICATION_ID"],
                environmentId: configuration["AWS_APP_CONFIG_ENVIRONMENT_ID"],
                configProfileId: configuration["AWS_APP_CONFIG_PROCESSING_PROFILE_ID"],
                awsOptions: options,
                optional: false,
                reloadAfter: configuration.GetValue<TimeSpan>("AWS_APP_CONFIG_PROCESSING_RELOAD")
            );

            return configuration;
        }
    }
}