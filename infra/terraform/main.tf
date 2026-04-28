terraform {
  required_version = ">= 1.6.0"
  required_providers {
    azurerm = {
      source  = "hashicorp/azurerm"
      version = "~> 3.100"
    }
  }
}

provider "azurerm" {
  features {}
}

resource "azurerm_resource_group" "main" {
  name     = "rg-arn-platform-dev"
  location = "eastus"
}

# TODO:
# - Azure Container Registry
# - Azure Container Apps Environment
# - Container App for Arn.Api
# - Log Analytics Workspace
# - Application Insights
# - Azure Service Bus Namespace with topic/subscriptions
