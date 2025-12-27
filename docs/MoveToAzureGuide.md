# Moving to Azure Cloud: Complete Migration Guide

**Status**: 📋 Planning Guide
**Last Updated**: 2025-12-27
**Estimated Migration Time**: 2-4 hours
**Difficulty**: Intermediate

---

## Table of Contents

1. [Overview](#overview)
2. [Prerequisites](#prerequisites)
3. [Azure Resources Required](#azure-resources-required)
4. [Cost Estimates](#cost-estimates)
5. [Migration Steps](#migration-steps)
6. [Configuration Changes](#configuration-changes)
7. [Deployment Process](#deployment-process)
8. [Testing in Cloud](#testing-in-cloud)
9. [Monitoring & Optimization](#monitoring--optimization)
10. [Rollback Strategy](#rollback-strategy)
11. [Best Practices](#best-practices)
12. [Troubleshooting](#troubleshooting)

---

## Overview

This guide walks you through migrating your **Code Review Analyzer** from local development (Azurite + SQL LocalDB) to **production Azure cloud** infrastructure.

### What Changes

| Component | Local Setup | Azure Cloud |
|-----------|-------------|-------------|
| **Functions Runtime** | Azure Functions Core Tools | Azure Functions App |
| **Storage** | Azurite (emulator) | Azure Storage Account |
| **Database** | SQL LocalDB | Azure SQL Database |
| **AI Service** | Azure OpenAI (existing) | Azure OpenAI (existing) |
| **Monitoring** | Console logs | Application Insights |
| **Secrets** | local.settings.json | Azure Key Vault |

### What Stays the Same

- ✅ Code (no changes needed!)
- ✅ Durable Functions orchestration logic
- ✅ Activity functions
- ✅ HTTP triggers
- ✅ Database schema

---

## Prerequisites

### 1. Azure Account

**Create Free Account** (if you don't have one):
- Go to: https://azure.microsoft.com/free/
- $200 credit for 30 days
- 12 months free services
- Always-free tier services

**Or use existing account**:
- Ensure you have Owner or Contributor role on the subscription

### 2. Azure CLI

**Install Azure CLI**:

**Windows**:
```powershell
# Using winget
winget install Microsoft.AzureCLI

# Or download MSI installer
# https://aka.ms/installazurecliwindows
```

**macOS**:
```bash
brew install azure-cli
```

**Linux**:
```bash
curl -sL https://aka.ms/InstallAzureCLIDeb | sudo bash
```

**Verify Installation**:
```bash
az --version
# Should show: azure-cli 2.x.x
```

### 3. Azure Functions Core Tools

**Already installed** (from local development):
```bash
func --version
# Should show: 4.x.x
```

### 4. Visual Studio / VS Code Extensions

**VS Code** (recommended):
- Azure Functions Extension
- Azure Account Extension
- Azure Resources Extension

**Visual Studio**:
- Azure Development Workload

---

## Azure Resources Required

### Resource Group

**Purpose**: Logical container for all resources
**Cost**: FREE

### Azure Functions App

**Purpose**: Host Durable Functions orchestration
**Recommended SKU**:
- **Development/Test**: Consumption Plan (pay-per-execution)
- **Production**: Premium Plan (EP1) for better performance

### Azure Storage Account

**Purpose**: Durable Functions state, queues, tables
**Recommended SKU**:
- **Standard General Purpose v2** (StorageV2)
- **LRS** (Locally Redundant Storage) for dev/test
- **GRS** (Geo-Redundant Storage) for production

### Azure SQL Database

**Purpose**: Store analysis results
**Recommended SKU**:
- **Development/Test**: Basic (5 DTU) - $5/month
- **Production**: S0 (10 DTU) - $15/month or higher

### Application Insights

**Purpose**: Monitoring, logging, telemetry
**Cost**: FREE tier includes 5GB/month

### Azure Key Vault (Optional but Recommended)

**Purpose**: Secure secret storage (connection strings, API keys)
**Cost**: $0.03 per 10,000 operations

---

## Cost Estimates

### Development/Test Environment

| Resource | SKU | Estimated Cost |
|----------|-----|----------------|
| Functions App | Consumption Plan | ~$5-10/month (1M executions) |
| Storage Account | Standard LRS | ~$2/month (10GB) |
| SQL Database | Basic (5 DTU) | ~$5/month |
| Application Insights | Free Tier | FREE (up to 5GB) |
| Key Vault | Standard | ~$1/month |
| **Total** | | **~$13-18/month** |

### Production Environment

| Resource | SKU | Estimated Cost |
|----------|-----|----------------|
| Functions App | Premium EP1 | ~$146/month (always-on) |
| Storage Account | Standard GRS | ~$5/month (50GB) |
| SQL Database | S0 (10 DTU) | ~$15/month |
| Application Insights | Pay-as-you-go | ~$2-5/month (typical) |
| Key Vault | Standard | ~$1/month |
| **Total** | | **~$169-172/month** |

**Cost Optimization Tips**:
- Use **Consumption Plan** if traffic is sporadic
- Enable **Auto-pause** on SQL Database (serverless tier)
- Set **Application Insights sampling** to reduce ingestion
- Use **reserved capacity** for long-term commitments (save 20-30%)

---

## Migration Steps

### Phase 1: Create Azure Resources (30 minutes)

#### Step 1.1: Login to Azure

```bash
# Login to Azure
az login

# Set default subscription (if you have multiple)
az account list --output table
az account set --subscription "YOUR_SUBSCRIPTION_ID"
```

#### Step 1.2: Create Resource Group

```bash
# Variables (customize these)
RESOURCE_GROUP="rg-codereview-prod"
LOCATION="eastus"  # or your preferred region

# Create resource group
az group create \
  --name $RESOURCE_GROUP \
  --location $LOCATION
```

#### Step 1.3: Create Storage Account

```bash
STORAGE_NAME="stcodereview$(openssl rand -hex 4)"  # Generates unique name

az storage account create \
  --name $STORAGE_NAME \
  --resource-group $RESOURCE_GROUP \
  --location $LOCATION \
  --sku Standard_LRS \
  --kind StorageV2

# Get connection string (save this!)
az storage account show-connection-string \
  --name $STORAGE_NAME \
  --resource-group $RESOURCE_GROUP \
  --query connectionString \
  --output tsv
```

**Save the connection string** - you'll need it later!

#### Step 1.4: Create Azure SQL Database

```bash
SQL_SERVER="sql-codereview-$(openssl rand -hex 4)"
SQL_DB="CodeReviewAnalyzer"
SQL_ADMIN="sqladmin"
SQL_PASSWORD="YourSecurePassword123!"  # Change this!

# Create SQL Server
az sql server create \
  --name $SQL_SERVER \
  --resource-group $RESOURCE_GROUP \
  --location $LOCATION \
  --admin-user $SQL_ADMIN \
  --admin-password $SQL_PASSWORD

# Create SQL Database
az sql db create \
  --resource-group $RESOURCE_GROUP \
  --server $SQL_SERVER \
  --name $SQL_DB \
  --service-objective Basic \
  --backup-storage-redundancy Local

# Configure firewall to allow Azure services
az sql server firewall-rule create \
  --resource-group $RESOURCE_GROUP \
  --server $SQL_SERVER \
  --name AllowAzureServices \
  --start-ip-address 0.0.0.0 \
  --end-ip-address 0.0.0.0

# Add your IP for management
MY_IP=$(curl -s https://ifconfig.me)
az sql server firewall-rule create \
  --resource-group $RESOURCE_GROUP \
  --server $SQL_SERVER \
  --name AllowMyIP \
  --start-ip-address $MY_IP \
  --end-ip-address $MY_IP

# Get connection string
echo "Server=tcp:$SQL_SERVER.database.windows.net,1433;Initial Catalog=$SQL_DB;Persist Security Info=False;User ID=$SQL_ADMIN;Password=$SQL_PASSWORD;MultipleActiveResultSets=True;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;"
```

**Save the SQL connection string** - you'll need it later!

#### Step 1.5: Create Application Insights

```bash
APPINSIGHTS_NAME="appi-codereview-prod"

az monitor app-insights component create \
  --app $APPINSIGHTS_NAME \
  --location $LOCATION \
  --resource-group $RESOURCE_GROUP \
  --application-type web

# Get instrumentation key
az monitor app-insights component show \
  --app $APPINSIGHTS_NAME \
  --resource-group $RESOURCE_GROUP \
  --query instrumentationKey \
  --output tsv
```

**Save the instrumentation key** - you'll need it later!

#### Step 1.6: Create Azure Functions App

```bash
FUNCTION_APP_NAME="func-codereview-$(openssl rand -hex 4)"

az functionapp create \
  --resource-group $RESOURCE_GROUP \
  --consumption-plan-location $LOCATION \
  --runtime dotnet-isolated \
  --runtime-version 8 \
  --functions-version 4 \
  --name $FUNCTION_APP_NAME \
  --storage-account $STORAGE_NAME \
  --app-insights $APPINSIGHTS_NAME
```

#### Step 1.7: Create Key Vault (Optional but Recommended)

```bash
KEYVAULT_NAME="kv-codereview-$(openssl rand -hex 4)"

az keyvault create \
  --name $KEYVAULT_NAME \
  --resource-group $RESOURCE_GROUP \
  --location $LOCATION

# Grant Functions App access to Key Vault
FUNCTION_APP_PRINCIPAL_ID=$(az functionapp identity assign \
  --name $FUNCTION_APP_NAME \
  --resource-group $RESOURCE_GROUP \
  --query principalId \
  --output tsv)

az keyvault set-policy \
  --name $KEYVAULT_NAME \
  --object-id $FUNCTION_APP_PRINCIPAL_ID \
  --secret-permissions get list
```

---

### Phase 2: Migrate Database Schema (15 minutes)

#### Step 2.1: Update Connection String

Create a temporary `appsettings.Production.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=tcp:YOUR_SQL_SERVER.database.windows.net,1433;Initial Catalog=CodeReviewAnalyzer;User ID=sqladmin;Password=YOUR_PASSWORD;MultipleActiveResultSets=True;Encrypt=True;"
  }
}
```

#### Step 2.2: Run Migrations

```bash
cd src/Functions

# Set environment to Production
export ASPNETCORE_ENVIRONMENT=Production

# Apply migrations to Azure SQL
dotnet ef database update --connection "YOUR_SQL_CONNECTION_STRING"

# Verify
# Connect with Azure Data Studio or SSMS and check tables exist
```

**Alternative: Manual SQL Script**:

```bash
# Generate SQL script
dotnet ef migrations script --output migration.sql

# Execute in Azure SQL using Azure Portal Query Editor or SSMS
```

---

### Phase 3: Configure Application Settings (15 minutes)

#### Option A: Using Azure Portal

1. Go to **Azure Portal** → Your Function App
2. Navigate to **Configuration** → **Application Settings**
3. Add the following settings:

| Name | Value | Source |
|------|-------|--------|
| `AzureWebJobsStorage` | Storage connection string | From Step 1.3 |
| `APPLICATIONINSIGHTS_CONNECTION_STRING` | App Insights connection | From Step 1.5 |
| `FUNCTIONS_WORKER_RUNTIME` | `dotnet-isolated` | Fixed value |
| `AzureOpenAI__Endpoint` | Your Azure OpenAI endpoint | Existing |
| `AzureOpenAI__ApiKey` | Your Azure OpenAI key | Existing |
| `AzureOpenAI__DeploymentName` | `gpt-4` | Existing |
| `AzureOpenAI__MaxTokens` | `2000` | Fixed value |
| `AzureOpenAI__Temperature` | `0.7` | Fixed value |

4. Add **Connection String**:
   - Name: `DefaultConnection`
   - Value: SQL connection string from Step 1.4
   - Type: `SQLAzure`

5. Click **Save**

#### Option B: Using Azure CLI

```bash
FUNCTION_APP_NAME="func-codereview-xxxxx"  # Your function app name

# Application Settings
az functionapp config appsettings set \
  --name $FUNCTION_APP_NAME \
  --resource-group $RESOURCE_GROUP \
  --settings \
    "AzureWebJobsStorage=$STORAGE_CONNECTION_STRING" \
    "APPLICATIONINSIGHTS_CONNECTION_STRING=$APPINSIGHTS_CONNECTION" \
    "AzureOpenAI__Endpoint=https://YOUR_RESOURCE.openai.azure.com/" \
    "AzureOpenAI__ApiKey=YOUR_API_KEY" \
    "AzureOpenAI__DeploymentName=gpt-4" \
    "AzureOpenAI__MaxTokens=2000" \
    "AzureOpenAI__Temperature=0.7"

# Connection String
az functionapp config connection-string set \
  --name $FUNCTION_APP_NAME \
  --resource-group $RESOURCE_GROUP \
  --connection-string-type SQLAzure \
  --settings DefaultConnection="$SQL_CONNECTION_STRING"
```

#### Option C: Using Key Vault References (Recommended for Production)

```bash
# Store secrets in Key Vault
az keyvault secret set \
  --vault-name $KEYVAULT_NAME \
  --name "SqlConnectionString" \
  --value "$SQL_CONNECTION_STRING"

az keyvault secret set \
  --vault-name $KEYVAULT_NAME \
  --name "AzureOpenAIKey" \
  --value "YOUR_API_KEY"

# Reference in Function App settings
az functionapp config appsettings set \
  --name $FUNCTION_APP_NAME \
  --resource-group $RESOURCE_GROUP \
  --settings \
    "SqlConnectionString=@Microsoft.KeyVault(SecretUri=https://$KEYVAULT_NAME.vault.azure.net/secrets/SqlConnectionString/)" \
    "AzureOpenAI__ApiKey=@Microsoft.KeyVault(SecretUri=https://$KEYVAULT_NAME.vault.azure.net/secrets/AzureOpenAIKey/)"
```

---

### Phase 4: Deploy Functions to Azure (30 minutes)

#### Step 4.1: Prepare for Deployment

Update `src/Functions/host.json` for production:

```json
{
  "version": "2.0",
  "logging": {
    "applicationInsights": {
      "samplingSettings": {
        "isEnabled": true,
        "maxTelemetryItemsPerSecond": 20,
        "excludedTypes": "Request"
      }
    },
    "logLevel": {
      "default": "Information",
      "Host.Results": "Information",
      "Function": "Information",
      "Host.Aggregator": "Trace"
    }
  },
  "extensions": {
    "durableTask": {
      "hubName": "CodeReviewAnalyzerHub",
      "storageProvider": {
        "connectionStringName": "AzureWebJobsStorage"
      },
      "maxConcurrentActivityFunctions": 20,
      "maxConcurrentOrchestratorFunctions": 10
    }
  }
}
```

**Note**: Increased concurrency limits for production.

#### Step 4.2: Build Release

```bash
cd src/Functions

# Clean and build
dotnet clean
dotnet build --configuration Release

# Publish to folder
dotnet publish --configuration Release --output ./publish
```

#### Step 4.3: Deploy to Azure

**Option A: Using Azure Functions Core Tools** (Recommended)

```bash
cd src/Functions

func azure functionapp publish $FUNCTION_APP_NAME
```

**Option B: Using Azure CLI**

```bash
cd src/Functions/publish

# Zip the publish folder
zip -r ../functions.zip .

# Deploy
az functionapp deployment source config-zip \
  --resource-group $RESOURCE_GROUP \
  --name $FUNCTION_APP_NAME \
  --src ../functions.zip
```

**Option C: Using VS Code**

1. Install **Azure Functions** extension
2. Click Azure icon in sidebar
3. Right-click on Function App → **Deploy to Function App**
4. Select your Function App from the list
5. Confirm deployment

**Option D: Using Visual Studio**

1. Right-click Functions project → **Publish**
2. Select **Azure** → **Azure Function App (Windows/Linux)**
3. Select your Function App
4. Click **Publish**

#### Step 4.4: Verify Deployment

```bash
# Check deployment status
az functionapp show \
  --name $FUNCTION_APP_NAME \
  --resource-group $RESOURCE_GROUP \
  --query state

# List functions
az functionapp function list \
  --name $FUNCTION_APP_NAME \
  --resource-group $RESOURCE_GROUP \
  --output table

# View logs
az functionapp log tail \
  --name $FUNCTION_APP_NAME \
  --resource-group $RESOURCE_GROUP
```

**Expected output**: Should see 9 functions listed
- 1 orchestrator
- 5 activities
- 3 HTTP triggers

---

## Configuration Changes

### Update local.settings.json (for future local dev)

Keep local.settings.json for local development, but add a note:

```json
{
  "IsEncrypted": false,
  "Values": {
    "AzureWebJobsStorage": "UseDevelopmentStorage=true",
    "FUNCTIONS_WORKER_RUNTIME": "dotnet-isolated",

    "AzureOpenAI__Endpoint": "https://your-resource.openai.azure.com/",
    "AzureOpenAI__ApiKey": "your-api-key-here",
    "AzureOpenAI__DeploymentName": "gpt-4",
    "AzureOpenAI__MaxTokens": "2000",
    "AzureOpenAI__Temperature": "0.7"
  },
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=CodeReviewAnalyzer;Trusted_Connection=True;MultipleActiveResultSets=true"
  },
  "Comment": "This file is for LOCAL development only. Production settings are in Azure Portal."
}
```

### Update .gitignore

Ensure secrets aren't committed:

```gitignore
# Azure Functions
local.settings.json
appsettings.Production.json

# Secrets
*.key
*.secrets.json
```

---

## Testing in Cloud

### Test 1: Health Check

```bash
# Get Function App URL
FUNCTION_URL=$(az functionapp show \
  --name $FUNCTION_APP_NAME \
  --resource-group $RESOURCE_GROUP \
  --query defaultHostName \
  --output tsv)

echo "Function App URL: https://$FUNCTION_URL"
```

### Test 2: Start Analysis Job

```bash
curl -X POST https://$FUNCTION_URL/api/analysis/start \
  -H "Content-Type: application/json" \
  -d '{
    "repositoryUrl": "https://github.com/dotnet/samples.git",
    "jobId": "azure-test-001",
    "maxFilesToAnalyze": 5
  }'
```

**Expected Response**:
```json
{
  "instanceId": "abc123...",
  "jobId": "azure-test-001",
  "statusQueryUrl": "/api/analysis/status/abc123...",
  "message": "Analysis started successfully"
}
```

### Test 3: Query Job Status

```bash
INSTANCE_ID="abc123..."  # From previous response

curl https://$FUNCTION_URL/api/analysis/status/$INSTANCE_ID
```

**Expected Response** (while running):
```json
{
  "instanceId": "abc123...",
  "runtimeStatus": "Running",
  "isCompleted": false
}
```

**Expected Response** (completed):
```json
{
  "instanceId": "abc123...",
  "runtimeStatus": "Completed",
  "output": {
    "jobId": "azure-test-001",
    "fileCount": 5,
    "totalViolations": 42,
    "totalTokensUsed": 5000
  },
  "isCompleted": true
}
```

### Test 4: Verify Database Storage

```bash
# Connect to Azure SQL using Azure Data Studio or SSMS
# Server: YOUR_SQL_SERVER.database.windows.net
# Database: CodeReviewAnalyzer
# Authentication: SQL Login (sqladmin / YOUR_PASSWORD)

# Run query:
SELECT * FROM AnalysisJobs ORDER BY CompletedAt DESC;
SELECT * FROM FileAnalyses WHERE JobId = 'azure-test-001';
SELECT * FROM Violations WHERE FileAnalysisId IN (SELECT Id FROM FileAnalyses WHERE JobId = 'azure-test-001');
```

### Test 5: Monitor in Application Insights

1. Go to **Azure Portal** → Application Insights resource
2. Navigate to **Live Metrics** → Watch real-time telemetry
3. Navigate to **Transaction Search** → Find specific requests
4. Navigate to **Performance** → View end-to-end transaction details

---

## Monitoring & Optimization

### Application Insights Queries

**Query 1: Job Completion Rate**

```kusto
traces
| where message contains "Analysis completed"
| summarize CompletedJobs = count() by bin(timestamp, 1h)
| render timechart
```

**Query 2: Average Job Duration**

```kusto
dependencies
| where name == "AnalyzeRepositoryOrchestrator"
| summarize avg(duration), percentile(duration, 95) by bin(timestamp, 1h)
| render timechart
```

**Query 3: Error Rate**

```kusto
exceptions
| summarize ErrorCount = count() by problemId, outerMessage
| order by ErrorCount desc
```

**Query 4: Token Usage**

```kusto
traces
| where message contains "tokens used"
| extend TokensUsed = extract(@"(\d+) tokens", 1, message)
| summarize TotalTokens = sum(toint(TokensUsed)) by bin(timestamp, 1d)
| render barchart
```

### Set Up Alerts

**Alert 1: High Error Rate**

```bash
az monitor metrics alert create \
  --name "High Error Rate" \
  --resource-group $RESOURCE_GROUP \
  --scopes "/subscriptions/YOUR_SUB/resourceGroups/$RESOURCE_GROUP/providers/Microsoft.Web/sites/$FUNCTION_APP_NAME" \
  --condition "avg requests/failed > 10" \
  --window-size 5m \
  --evaluation-frequency 1m \
  --action-group "YOUR_ACTION_GROUP"
```

**Alert 2: SQL DTU Usage**

```bash
az monitor metrics alert create \
  --name "High SQL DTU" \
  --resource-group $RESOURCE_GROUP \
  --scopes "/subscriptions/YOUR_SUB/resourceGroups/$RESOURCE_GROUP/providers/Microsoft.Sql/servers/$SQL_SERVER/databases/$SQL_DB" \
  --condition "avg dtu_used > 80" \
  --window-size 15m \
  --evaluation-frequency 5m
```

### Performance Optimization

**1. Enable Always-On (for Premium Plan)**

```bash
az functionapp config set \
  --name $FUNCTION_APP_NAME \
  --resource-group $RESOURCE_GROUP \
  --always-on true
```

**2. Configure Scale-Out Rules**

Azure Portal → Function App → Scale Out → Configure autoscale rules

**3. SQL Database Optimization**

```sql
-- Create indexes for frequently queried columns
CREATE INDEX IX_FileAnalyses_JobId ON FileAnalyses(JobId);
CREATE INDEX IX_Violations_FileAnalysisId ON Violations(FileAnalysisId);
CREATE INDEX IX_Violations_Severity ON Violations(Severity);

-- Update statistics
UPDATE STATISTICS AnalysisJobs;
UPDATE STATISTICS FileAnalyses;
UPDATE STATISTICS Violations;
```

**4. Enable Blob Storage for Large Results (Future)**

For very large analysis results, consider offloading to Blob Storage:
- Store detailed violations in blobs
- Store only summaries in SQL
- Reference blob URLs in database

---

## Rollback Strategy

### Scenario 1: Deployment Failed

```bash
# List deployment history
az functionapp deployment list-publishing-profiles \
  --name $FUNCTION_APP_NAME \
  --resource-group $RESOURCE_GROUP

# Rollback to previous deployment
# (Azure Functions doesn't have built-in rollback, so redeploy previous version)

# Best practice: Tag releases in Git
git checkout v1.0.0  # Previous working version
cd src/Functions
func azure functionapp publish $FUNCTION_APP_NAME
```

### Scenario 2: Database Migration Issues

```bash
# Rollback database migration
cd src/Functions
dotnet ef migrations remove --force

# Reapply only up to specific migration
dotnet ef database update PreviousMigrationName
```

### Scenario 3: Complete Rollback to Local

```bash
# Stop Azure Function App (to avoid charges)
az functionapp stop \
  --name $FUNCTION_APP_NAME \
  --resource-group $RESOURCE_GROUP

# Continue using local setup
# No changes needed - local.settings.json still works!
```

---

## Best Practices

### Security

1. **Never commit secrets** to source control
2. **Use Managed Identity** for Azure-to-Azure communication
3. **Enable HTTPS only** on Function App
4. **Restrict CORS** to specific origins
5. **Use Key Vault** for all secrets
6. **Enable SQL firewall rules** (specific IPs only)
7. **Rotate keys regularly** (90 days recommended)

### Reliability

1. **Enable Application Insights** sampling to reduce noise
2. **Set up health checks** on critical endpoints
3. **Configure retry policies** on external dependencies
4. **Use availability tests** to monitor uptime
5. **Enable backup** on SQL Database (automated backups enabled by default)

### Cost Optimization

1. **Use Consumption Plan** if traffic is sporadic
2. **Enable auto-pause** on SQL Database (serverless tier)
3. **Set retention policies** on Application Insights (30 days)
4. **Use reserved capacity** for long-term commitments
5. **Monitor costs** with Azure Cost Management + Budgets

### Performance

1. **Enable Always-On** for consistent performance (Premium plan)
2. **Configure scale-out rules** based on queue depth
3. **Use connection pooling** for SQL
4. **Cache frequently accessed data** (Azure Redis Cache)
5. **Monitor cold starts** and optimize if needed

### Monitoring

1. **Set up alerts** for errors, performance, costs
2. **Create custom dashboards** in Application Insights
3. **Enable distributed tracing** for end-to-end visibility
4. **Log structured data** (JSON) for easier querying
5. **Set up log retention** policies

---

## Troubleshooting

### Issue: Functions not appearing in Azure Portal

**Symptoms**: Deployed successfully but functions not listed

**Causes**:
- Incorrect runtime version
- Missing dependencies
- Configuration errors

**Solution**:
```bash
# Check runtime version
az functionapp config show \
  --name $FUNCTION_APP_NAME \
  --resource-group $RESOURCE_GROUP

# Verify it shows:
# "linuxFxVersion": "DOTNET-ISOLATED|8.0"

# Restart function app
az functionapp restart \
  --name $FUNCTION_APP_NAME \
  --resource-group $RESOURCE_GROUP

# Check logs
az functionapp log tail \
  --name $FUNCTION_APP_NAME \
  --resource-group $RESOURCE_GROUP
```

### Issue: SQL connection timeout

**Symptoms**: "Cannot connect to SQL Server" errors

**Causes**:
- Firewall blocking connection
- Incorrect connection string
- SQL server paused (serverless tier)

**Solution**:
```bash
# Add Function App outbound IPs to SQL firewall
OUTBOUND_IPS=$(az functionapp show \
  --name $FUNCTION_APP_NAME \
  --resource-group $RESOURCE_GROUP \
  --query outboundIpAddresses \
  --output tsv)

# Add each IP
for IP in $(echo $OUTBOUND_IPS | tr ',' '\n'); do
  az sql server firewall-rule create \
    --resource-group $RESOURCE_GROUP \
    --server $SQL_SERVER \
    --name "FunctionApp-$IP" \
    --start-ip-address $IP \
    --end-ip-address $IP
done

# Or use VNet integration for better security
```

### Issue: High costs

**Symptoms**: Unexpected Azure bill

**Causes**:
- Premium plan running 24/7
- High Application Insights ingestion
- Many AI API calls

**Solution**:
```bash
# Check current costs
az consumption usage list \
  --start-date 2025-01-01 \
  --end-date 2025-01-31 \
  --query "[?contains(instanceName, 'codereview')].{Resource:instanceName, Cost:pretaxCost}" \
  --output table

# Set budget alert
az consumption budget create \
  --budget-name "CodeReview-Monthly-Budget" \
  --amount 100 \
  --time-grain Monthly \
  --start-date 2025-01-01 \
  --end-date 2026-01-01 \
  --resource-group $RESOURCE_GROUP

# Downgrade to Consumption Plan if appropriate
az functionapp plan update \
  --name $FUNCTION_APP_NAME \
  --resource-group $RESOURCE_GROUP \
  --sku Y1  # Consumption
```

### Issue: Slow performance

**Symptoms**: Jobs taking much longer than local

**Causes**:
- Cold starts (Consumption plan)
- Low SQL DTU
- Network latency

**Solution**:
```bash
# Enable Always-On (Premium plan only)
az functionapp config set \
  --name $FUNCTION_APP_NAME \
  --resource-group $RESOURCE_GROUP \
  --always-on true

# Scale up SQL Database
az sql db update \
  --resource-group $RESOURCE_GROUP \
  --server $SQL_SERVER \
  --name $SQL_DB \
  --service-objective S1  # 20 DTU

# Enable VNet integration to reduce latency
```

### Issue: Orchestrator not resuming after restart

**Symptoms**: Jobs stuck in "Running" state

**Causes**:
- Storage account connection lost
- Corrupted state

**Solution**:
```bash
# Check Durable Functions storage
# Azure Portal → Storage Account → Tables
# Look for tables starting with "DurableTask"

# Restart Function App
az functionapp restart \
  --name $FUNCTION_APP_NAME \
  --resource-group $RESOURCE_GROUP

# If still stuck, terminate and restart
curl -X POST https://$FUNCTION_URL/api/analysis/terminate/$INSTANCE_ID
```

---

## Post-Migration Checklist

- [ ] All Azure resources created successfully
- [ ] Database schema migrated to Azure SQL
- [ ] Application settings configured
- [ ] Secrets stored in Key Vault
- [ ] Functions deployed and running
- [ ] Test job completed successfully
- [ ] Results stored in Azure SQL
- [ ] Application Insights receiving telemetry
- [ ] Alerts configured
- [ ] Cost budgets set
- [ ] Documentation updated with production URLs
- [ ] Team notified of new endpoints
- [ ] Local development still works (Azurite + LocalDB)

---

## Summary

### Migration Phases

1. ✅ **Phase 1**: Create Azure resources (30 min)
2. ✅ **Phase 2**: Migrate database schema (15 min)
3. ✅ **Phase 3**: Configure application settings (15 min)
4. ✅ **Phase 4**: Deploy functions (30 min)

**Total Time**: ~2-4 hours (depending on familiarity with Azure)

### What You Get

- ✅ Production-ready infrastructure
- ✅ Automatic scaling
- ✅ 99.95% SLA
- ✅ Built-in monitoring
- ✅ Secure secret management
- ✅ Geographic redundancy (optional)
- ✅ Professional support (Azure Support Plans)

### Next Steps

1. Monitor for 1 week
2. Optimize based on real usage
3. Set up CI/CD pipeline (Azure DevOps or GitHub Actions)
4. Configure disaster recovery
5. Plan capacity based on load

---

**Migration Complete!** 🎉

Your Code Review Analyzer is now running on Azure with enterprise-grade infrastructure!

For questions or issues, refer to:
- [Azure Functions Documentation](https://learn.microsoft.com/azure/azure-functions/)
- [Azure SQL Database Documentation](https://learn.microsoft.com/azure/azure-sql/)
- [Application Insights Documentation](https://learn.microsoft.com/azure/azure-monitor/app/app-insights-overview)

---

*Last Updated: 2025-12-27*
*Guide Version: 1.0*
