terraform {
  required_version = ">= 1.12"
  required_providers {
    aws = {
      source  = "hashicorp/aws"
      version = "6.55.0"
    }
  }
  backend "s3" {
    bucket = var.aws.bucket
    key    = var.aws.key
    region = var.aws.region
  }
}

provider "aws" {
  region = var.aws.region

  default_tags {
    tags = merge(var.aws.tags, {})
  }
}

locals {
  deployment_strategy_name_source = lower(var.app_config.name)
  deployment_strategy_name_hash   = substr(sha256(local.deployment_strategy_name_source), 0, 8)
  deployment_strategy_name        = "${substr(local.deployment_strategy_name_source, 0, 46)}-instant-${local.deployment_strategy_name_hash}"
  settings_files                  = fileset("${path.root}/settings", "**/*.yml")
  settings = {
    for file in local.settings_files :
    replace(trimsuffix(file, ".yml"), "/", "_") => yamldecode(file("${path.root}/settings/${file}"))
  }
}

resource "aws_appconfig_application" "this" {
  name        = var.app_config.name
  description = var.app_config.description
}


module "profile" {
  source           = "./modules/profile"
  for_each         = local.settings
  application_id   = aws_appconfig_application.this.id
  application_name = var.app_config.name
  name             = each.key
}

resource "aws_appconfig_deployment_strategy" "this" {
  name                           = local.deployment_strategy_name
  description                    = "Instant deployment strategy for ${var.app_config.name}."
  deployment_duration_in_minutes = 0
  final_bake_time_in_minutes     = 0
  growth_factor                  = 100
  growth_type                    = "LINEAR"
  replicate_to                   = "NONE"
}

module "environment" {
  source           = "./modules/env"
  application_id   = aws_appconfig_application.this.id
  environment_name = var.environment
}

module "config" {
  source                   = "./modules/config"
  for_each                 = local.settings
  application_id           = aws_appconfig_application.this.id
  configuration_profile_id = module.profile[each.key].configuration_profile_id
  deployment_strategy_id   = aws_appconfig_deployment_strategy.this.id
  environment_name         = module.environment.environment_name
  environment_id           = module.environment.environment_id
  content                  = each.value["content"]
}

module "application_iam" {
  source            = "./modules/iam"
  for_each          = local.settings
  role_name_prefix  = each.value["role_prefix"]
  principal_arn     = var.aws.principal_arn
  configuration_arn = "${module.environment.environment_arn}/configuration/${module.profile[each.key].configuration_profile_id}"
}
