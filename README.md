# AWS AppConfig with .NET Configuration

This proof of concept demonstrates how an ASP.NET Core application can load multiple AWS AppConfig configuration profiles through the standard .NET configuration system. Each profile is registered as an independent, reloadable `IConfiguration` provider and can refresh on its own schedule.

The sample also compares direct `IConfiguration` access with the `IOptions<T>`, `IOptionsSnapshot<T>`, and `IOptionsMonitor<T>` interfaces after AWS AppConfig publishes updated values.

## Architecture

```mermaid
flowchart TD
    YAML["Settings YAML files"] --> TF["Terraform/OpenTofu"]
    TF --> AppConfig["AWS AppConfig<br/>application and environment"]
    AppConfig --> Shared["shared profile<br/>configurable refresh"]
    AppConfig --> Processing["processing profile<br/>configurable refresh"]
    Shared --> Configuration[".NET IConfiguration"]
    Processing --> Configuration
    Configuration --> Options["Options interfaces"]
    Options --> API["Minimal API endpoints"]
```

OpenTofu creates:

- One AWS AppConfig application and one shared environment.
- A configuration profile and hosted configuration version for every YAML file in `iac/settings`.
- An immediate deployment strategy and a deployment for each profile.
- A restricted IAM reader role for each profile. Each role can start a configuration session and retrieve only its corresponding configuration.

The API registers two AWS AppConfig providers against the same application and environment:

| Profile | Configuration section | Refresh setting |
| --- | --- | --- |
| `shared` | `Shared` | `AWS_APP_CONFIG_SHARED_RELOAD` |
| `processing` | `Processing` | `AWS_APP_CONFIG_PROCESSING_RELOAD` |

Because the profiles use distinct configuration sections, their values are merged into one `IConfiguration` without key collisions. Each polling interval is configured independently, so different values can be used to observe each profile refreshing on its own schedule.

## API scenarios

The API exposes four endpoints, all returning the combined `Shared` and `Processing` configuration. The options endpoints demonstrate the behavior of the [.NET options interfaces](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/configuration/options?view=aspnetcore-10.0#options-interfaces):

| Endpoint | Interface | Behavior |
| --- | --- | --- |
| `GET /configuration` | `IConfiguration` | Reads current values after their provider reloads, using explicit keys and sections. |
| `GET /options` | `IOptions<T>` | Uses singleton, cached option values that don't reflect later configuration changes. |
| `GET /options-snapshot` | `IOptionsSnapshot<T>` | Recomputes and caches values once per request, reflecting updates on subsequent requests. |
| `GET /options-monitor` | `IOptionsMonitor<T>` | Exposes current reloadable values and supports change notifications. |

Scalar provides an interactive OpenAPI UI when the API runs in the Development environment.

## Prerequisites

- .NET 10 SDK.
- OpenTofu 1.12 or later.
- An AWS CLI profile with permission to provision the resources and assume the generated reader roles.
- An existing S3 backend for the OpenTofu state.

## Provision the AWS resources

Create a local `iac/terraform.tfvars` containing the values declared by `iac/variables.tf`. The file is intentionally ignored because backend, account, and environment values are installation-specific.

Set the S3 state location, AWS region, principal allowed to assume the reader roles, common tags, environment, and AppConfig application metadata:

```hcl
aws = {
  bucket        = "<state-bucket>"
  key           = "<state-key>"
  region        = "us-east-1"
  principal_arn = "arn:aws:iam::<account-id>:role/<trusted-role-name>"
  tags          = { managed_by = "opentofu" }
}

environment = "development"

app_config = {
  name        = "dotnet-poc"
  description = "AWS AppConfig and .NET configuration PoC."
}
```

`principal_arn` identifies the single AWS principal trusted to assume the generated reader roles. It can be an IAM user or role ARN (or another principal supported by an IAM trust policy with the `AWS` principal type); the current module does not accept service principals.

From the `iac` directory, initialize and inspect the infrastructure before applying it:

```shell
tofu init
tofu plan
tofu apply -parallelism=1
```

AWS AppConfig permits only one active deployment at a time per environment. The current OpenTofu configuration creates deployments dynamically, so `-parallelism=1` prevents profiles from being deployed concurrently. This serializes the entire apply and is an intentional PoC constraint.

After provisioning, use `tofu output` to obtain the application, environment, profile, and reader-role identifiers required by the API.

## Configure local User Secrets

The API reads its AWS settings through .NET configuration. For local Development runs, place them in [.NET User Secrets](https://learn.microsoft.com/aspnet/core/security/app-secrets) rather than committing environment-specific values.

Use the following document as a template. All AWS identifiers and role names below are placeholders. The one-minute and two-minute reload intervals are illustrative values that can be changed independently:

```json
{
  "AWS_PROFILE": "default",
  "AWS_REGION": "us-east-1",
  "AWS_APP_CONFIG_APPLICATION_ID": "<application-id>",
  "AWS_APP_CONFIG_ENVIRONMENT_ID": "<environment-id>",
  "AWS_APP_CONFIG_SHARED_PROFILE_ID": "<shared-profile-id>",
  "AWS_APP_CONFIG_PROCESSING_PROFILE_ID": "<processing-profile-id>",
  "AWS_APP_CONFIG_SHARED_ROLE_ARN": "arn:aws:iam::<account-id>:role/<shared-reader-role>",
  "AWS_APP_CONFIG_PROCESSING_ROLE_ARN": "arn:aws:iam::<account-id>:role/<processing-reader-role>",
  "AWS_APP_CONFIG_SHARED_RELOAD": "00:01:00",
  "AWS_APP_CONFIG_PROCESSING_RELOAD": "00:02:00"
}
```

Save the populated document in a temporary location outside the repository, then import all values from the repository root:

```shell
cat /path/to/aws-appconfig-poc-secrets.json | dotnet user-secrets set --project src/Api
```

On Windows Command Prompt, use `type` instead of `cat`. User Secrets are intended for local development and are not encrypted, so protect the temporary document and remove it after importing the values.

## Run the API

From the repository root:

```shell
dotnet restore
dotnet run --project src/Api --launch-profile http
```

The launch profile opens Scalar. Call each endpoint once, deploy a change to either YAML profile, wait for that profile's refresh interval, and call the endpoints again to compare their update behavior.

## Repository layout

```text
.
├── iac/
│   ├── modules/       # Reusable AppConfig and IAM modules
│   ├── settings/      # Profile metadata and configuration content
│   └── *.tf           # Root OpenTofu configuration and outputs
└── src/Api/
    ├── Endpoints/     # IConfiguration and options demonstrations
    ├── Extensions/    # AWS AppConfig provider registration
    └── Options/       # Strongly typed configuration records
```
