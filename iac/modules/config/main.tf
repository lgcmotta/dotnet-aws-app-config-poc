variable "application_id" {
  description = "ID of the existing AWS AppConfig application."
  type        = string
}

variable "environment_id" {
  description = "ID of the AWS AppConfig environment that receives the configuration deployment."
  type        = string
}

variable "configuration_profile_id" {
  description = "ID of the AWS AppConfig configuration profile that owns the hosted version."
  type        = string
}

variable "deployment_strategy_id" {
  description = "ID of the AWS AppConfig deployment strategy used for the configuration deployment."
  type        = string
}

variable "environment_name" {
  description = "Name of the AWS AppConfig environment that receives the configuration deployment."
  type        = string
}

variable "content" {
  description = "Object-shaped configuration content to encode as JSON and store in AWS AppConfig."
  type        = any
}

resource "aws_appconfig_hosted_configuration_version" "this" {
  application_id           = var.application_id
  configuration_profile_id = var.configuration_profile_id
  content                  = jsonencode(var.content)
  content_type             = "application/json"
  description              = "Hosted settings for the ${var.environment_name} environment."
}

resource "aws_appconfig_deployment" "this" {
  application_id           = var.application_id
  configuration_profile_id = var.configuration_profile_id
  configuration_version    = aws_appconfig_hosted_configuration_version.this.version_number
  deployment_strategy_id   = var.deployment_strategy_id
  environment_id           = var.environment_id
  description              = "Deploy settings to the ${var.environment_name} environment."
}

output "hosted_configuration_version_number" {
  description = "Version number of the hosted AWS AppConfig configuration."
  value       = aws_appconfig_hosted_configuration_version.this.version_number
}

output "deployment_id" {
  description = "ID of the AWS AppConfig deployment."
  value       = aws_appconfig_deployment.this.id
}

output "deployment_number" {
  description = "Sequence number of the AWS AppConfig deployment."
  value       = aws_appconfig_deployment.this.deployment_number
}

output "deployment_state" {
  description = "State of the AWS AppConfig deployment."
  value       = aws_appconfig_deployment.this.state
}

output "deployment_strategy_id" {
  description = "ID of the AWS AppConfig deployment strategy."
  value       = var.deployment_strategy_id
}
