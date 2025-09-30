using System;
using MassTransit;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using NewRelic.Api.Agent;

namespace NewRelicTestApi.MassTransit;

public class Message
{
    public string Text { get; set; }
}

public class MessageConsumer : IConsumer<Message>
{
    private readonly ILogger<MessageConsumer> _logger;

    public MessageConsumer(ILogger<MessageConsumer> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    [Transaction]
    public Task Consume(ConsumeContext<Message> context)
    {

        NewRelic.Api.Agent.NewRelic.SetTransactionName("Consume","MessageConsumer");
        _logger.LogInformation("Received Text: {Text}", context.Message.Text);

        return Task.CompletedTask;
    }
}
