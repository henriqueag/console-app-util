using Bogus;
using MassTransit;
using MassTransit.DependencyInjection;

namespace ConsoleAppUtil.InMemoryMessageBus;

public record Ping(ConsoleKey Key);

public class PingPong(ILogger<PingPong> logger) : IConsumer<Ping>
{
    public Task Consume(ConsumeContext<Ping> context)
    {
        logger.LogInformation("Pressed Key {Key}", context.Message.Key.ToString());
        return Task.CompletedTask;
    }
}

public class InMemoryMessageBusExecutable(Bind<ISecondBus, IPublishEndpoint> publishEndpoint, ILogger<InMemoryMessageBusExecutable> logger) : IExecutable
{
    public string ComponentName => Constants.ComponentName.InMemoryMessageBus;
    
    public async Task ExecuteAsync()
    {
        var counter = 0;
        while (counter < 10)
        {
            logger.LogInformation("Aperte qualquer tecla: ");
            await publishEndpoint.Value.Publish(new Ping(Console.ReadKey().Key));
            counter++;
        }
    }
}