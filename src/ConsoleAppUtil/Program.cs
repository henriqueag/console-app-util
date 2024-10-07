using ConsoleAppUtil;
using ConsoleAppUtil.Cryptography;
using ConsoleAppUtil.InheritanceEfCore;
using ConsoleAppUtil.InMemoryMessageBus;
using ConsoleAppUtil.TcpServer;
using MassTransit;
using Serilog;

var builder = Host.CreateDefaultBuilder(args);

builder.ConfigureServices((ctx, services) =>
{
    services.AddSerilog(logger => logger.ReadFrom.Configuration(ctx.Configuration));

    services.AddMassTransit(config =>
    {
        config.AddConsumers(typeof(Program).Assembly);
        config.UsingInMemory((context, cfg) =>
        {
            cfg.ConfigureEndpoints(context);
        });
    });

    services.AddMassTransit<ISecondBus>(config =>
    {
        config.AddConsumers(typeof(Program).Assembly);
        config.UsingInMemory((context, cfg) =>
        {
            cfg.ConfigureEndpoints(context);
        });
    });
    
    services
        .AddKeyedSingleton<IExecutable, CryptographyExecutable>(Constants.ComponentName.Cryptography)
        .AddKeyedSingleton<IExecutable, InheritanceEfCoreExecutable>(Constants.ComponentName.InheritanceEfCore)
        .AddKeyedSingleton<IExecutable, InMemoryMessageBusExecutable>(Constants.ComponentName.InMemoryMessageBus)
        .AddKeyedSingleton<IExecutable, TcpServerExecutable>(Constants.ComponentName.TcpServer)
        ;
    
    services.AddHostedService<OrchestratorBackgroundService>();
});

var host = builder.Build();
await host.RunAsync();