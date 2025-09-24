# Introduction 
This project is to confirm and demonstrate that updating from New Relic Agent 10.41.0 
causes significant duration increases in traces involving azure service bus. 

# Getting Started
## Prerequisites
- Azure Service Bus with existing topic
- New Relic Licence 

## Set Up
Either populate appSettings.json or add user secrets for the following
 - AzureServiceBusConnectionString
 - ServiceBusTopic
 - ServiceBusQueue

Update .env file to set a valid new relic licence key in the follow variable
- LICENCE_KEY

# Build and Test
- Run the application using the Docker-compose profile from Visual Studio (or run docker compose manually from the root directory)
- Send empty GET request to https://localhost:5301/publish 
- Check New Relic traces for entity "NewRelicTestApi - (Local Docker)"
- Adjust Dockerfile New Relic Agent Version to compare traces for v10.41.0 and latest
