using MassTransit;
using NewRelic.Api.Agent;

namespace NewRelicTestApi.MassTransit;

using global::MassTransit.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class NewRelicTagReceiveFilter<T> :
    IFilter<T>
    where T : class, PipeContext
{
    
    public NewRelicTagReceiveFilter()
    {
        
    }

    public void Probe(ProbeContext context)
    {
        context.CreateFilterScope("NewRelicTagReceiveFilter");
    }
    [Trace]
    public async Task Send(T context, IPipe<T> next)
    {
        
        await next.Send(context).ConfigureAwait(false);

    }
}

public class NewRelicTagReceiveFilterSpecification<T> :
    IPipeSpecification<T>
    where T : class, PipeContext
{
    
    public NewRelicTagReceiveFilterSpecification()
    {
      
    }

    public void Apply(IPipeBuilder<T> builder)
    {
        builder.AddFilter(new NewRelicTagReceiveFilter<T>());
    }

    public IEnumerable<ValidationResult> Validate()
    {
        yield break;
    }
}

public static class ReceiveFilterConfigurationExtensions
{
    /// <summary>
    /// Adds a logging receive-filter to the receive pipeline.
    /// If you want DI-logged messages, pass an ILoggerFactory from your host.
    /// </summary>
    public static void UseNewRelicTagReceiveFilter<T>(this IPipeConfigurator<T> configurator)
        where T : class, PipeContext
    {
        if (configurator == null) throw new ArgumentNullException(nameof(configurator));
        configurator.AddPipeSpecification(new NewRelicTagReceiveFilterSpecification<T>());
    }
}
