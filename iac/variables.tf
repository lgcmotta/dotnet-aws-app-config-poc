variable "aws" {
  description = "AWS provider, remote-state backend, default tags, and trusted principal settings."
  type = object({
    bucket        = string
    key           = string
    region        = string
    tags          = map(string)
    principal_arn = string
  })
}

variable "environment" {
  description = "Name of the AWS AppConfig environment created for the application."
  type        = string
}

variable "app_config" {
  description = "Name and description of the AWS AppConfig application."
  type = object({
    name        = string
    description = string
  })
}
