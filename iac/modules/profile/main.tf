variable "application_id" {
  description = "ID of the existing AWS AppConfig application."
  type        = string
}

variable "name" {
  description = "Name of the AWS AppConfig configuration profile."
  type        = string
}

variable "application_name" {
  description = "Name of the existing AWS AppConfig application."
  type        = string
}


resource "aws_appconfig_configuration_profile" "this" {
  application_id = var.application_id
  name           = var.name
  description    = "Free-form application settings for ${var.application_name}."
  location_uri   = "hosted"
  type           = "AWS.Freeform"
}

output "configuration_profile_id" {
  description = "ID of the AWS AppConfig configuration profile."
  value       = aws_appconfig_configuration_profile.this.configuration_profile_id
}

output "configuration_profile_name" {
  description = "Name of the AWS AppConfig configuration profile."
  value       = aws_appconfig_configuration_profile.this.name
}
