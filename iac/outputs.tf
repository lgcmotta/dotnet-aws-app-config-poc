output "application_id" {
  description = "ID of the AWS AppConfig application."
  value       = aws_appconfig_application.this.id
}

output "application_name" {
  description = "Name of the AWS AppConfig application."
  value       = aws_appconfig_application.this.name
}

output "deployment_strategy_id" {
  description = "ID of the instant AWS AppConfig deployment strategy."
  value       = aws_appconfig_deployment_strategy.this.id
}

output "environment" {
  description = "Shared AWS AppConfig environment used by every configuration profile."
  value = {
    id   = module.environment.environment_id
    name = module.environment.environment_name
  }
}

output "profiles" {
  description = "AWS AppConfig profile, deployment, and reader-role details keyed by profile name."
  value = {
    for name, profile in module.profile :
    name => {
      id                                  = profile.configuration_profile_id
      name                                = profile.configuration_profile_name
      configuration_arn                   = "${module.environment.environment_arn}/configuration/${profile.configuration_profile_id}"
      hosted_configuration_version_number = module.config[name].hosted_configuration_version_number
      deployment_id                       = module.config[name].deployment_id
      deployment_number                   = module.config[name].deployment_number
      deployment_state                    = module.config[name].deployment_state
      reader_role_arn                     = module.application_iam[name].role_arn
    }
  }
}
