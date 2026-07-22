variable "role_name_prefix" {
  description = "Prefix used to construct the name of the IAM role that reads AWS AppConfig."
  type        = string
}

variable "principal_arn" {
  description = "ARN of the AWS principal allowed to assume this role."
  type        = string
}

variable "configuration_arn" {
  description = "ARN of the AWS AppConfig configuration that the role can read."
  type        = string
}

data "aws_iam_policy_document" "assume_role" {
  statement {
    effect  = "Allow"
    actions = ["sts:AssumeRole"]

    principals {
      type        = "AWS"
      identifiers = [var.principal_arn]
    }
  }
}

data "aws_iam_policy_document" "this" {
  statement {
    effect = "Allow"
    actions = [
      "appconfig:GetLatestConfiguration",
      "appconfig:StartConfigurationSession",
    ]
    resources = [var.configuration_arn]
  }
}

resource "aws_iam_role" "this" {
  name               = "${var.role_name_prefix}Role"
  assume_role_policy = data.aws_iam_policy_document.assume_role.json
}

resource "aws_iam_role_policy" "this" {
  name   = "appconfig-reader"
  role   = aws_iam_role.this.id
  policy = data.aws_iam_policy_document.this.json
}

output "role_arn" {
  description = "ARN of the IAM role used to read AWS AppConfig."
  value       = aws_iam_role.this.arn
}
