using System;
using System.Threading.Tasks;
using MassTransit;
using Microsoft.AspNetCore.Mvc;
using NewRelicTestApi.MassTransit;

namespace NewRelicTestApi.Controllers;

[ApiController]
[Route("Publish")]
public class PublishCommandController : ControllerBase
{
    private readonly IBus _bus;
    public PublishCommandController(IBus bus)
    {
        _bus = bus ?? throw new ArgumentNullException(nameof(bus));
    }

    [HttpGet(Name = "PublishCommand")]
    public async Task Publish()
    {
        var message = new Message { Text = $"New message at :{DateTimeOffset.Now}" };
        await _bus.Publish(message);
    }
}
