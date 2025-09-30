using System;
using MassTransit;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NewRelicTestApi;
using NewRelicTestApi.MassTransit;

public class Program
{
    public static int Main(string[] args)
    {
        try
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Host.ConfigureAppConfiguration((context, configBuilder) =>
            {
                configBuilder.AddUserSecrets(typeof(Program).Assembly);
            });

            builder.Services.AddControllers();
            builder.Services.AddOpenApi();
            builder.Services.Configure<ApplicationSettings>(builder.Configuration.GetSection(ApplicationSettings.SettingsName));

            var settings = builder.Configuration.GetSection(ApplicationSettings.SettingsName).Get<ApplicationSettings>();

            // Masstransit configuration
            builder.Services.AddMassTransit(x =>
            {
                x.AddConsumer<MessageConsumer>();

                x.UsingAzureServiceBus((context, cfg) =>
                {
                    cfg.UseNewRelicTagReceiveFilter();
                    cfg.Host(settings.AzureServiceBusConnectionString);

                    cfg.Message<Message>(x => x.SetEntityName(settings.ServiceBusTopic));

                    cfg.ReceiveEndpoint(settings.ServiceBusQueue, e =>
                    {
                        e.ConfigureConsumeTopology = false;
                        e.ConfigureConsumer<MessageConsumer>(context);

                        e.Subscribe(settings.ServiceBusTopic, "test.subscription");
                    }); 
                });
            });

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();
            app.MapControllers();
            app.Run();

            return 0;
        }
        catch (Exception ex)
        {
            return 1;
        }
    }
}
