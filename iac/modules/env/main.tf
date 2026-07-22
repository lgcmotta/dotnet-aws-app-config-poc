variable "application_id" {
  description = "ID of the existing AWS AppConfig application."
  type        = string
}


variable "environment_name" {
  description = "Name of the AWS AppConfig environment created by this module."
  type        = string
}

resource "aws_appconfig_environment" "this" {
  application_id = var.application_id
  name           = var.environment_name
  description    = "AWS AppConfig environment for ${var.environment_name}."
}

output "environment_arn" {
  description = "ARN of the AWS AppConfig environment."
  value       = aws_appconfig_environment.this.arn
}

output "environment_id" {
  description = "ID of the AWS AppConfig environment."
  value       = aws_appconfig_environment.this.environment_id
}

output "environment_name" {
  description = "Name of the AWS AppConfig environment."
  value       = aws_appconfig_environment.this.name
}
