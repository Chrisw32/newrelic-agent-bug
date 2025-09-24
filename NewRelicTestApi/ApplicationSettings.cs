namespace NewRelicTestApi;

public class ApplicationSettings
{
    public const string SettingsName = "Application";

    public string AzureServiceBusConnectionString { get; set; }
    public string ServiceBusTopic { get; set; }
    public string ServiceBusQueue { get; set; }
}
