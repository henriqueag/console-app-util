using ConsoleAppUtil;
using ConsoleAppUtil.FilterOnNestedObject;
using Serilog;

var builder = Host.CreateDefaultBuilder(args);

builder.ConfigureServices((ctx, services) =>
{
    services.AddSerilog(logger => logger.ReadFrom.Configuration(ctx.Configuration));
    
    services
        .AddKeyedSingleton<IExecutable, FilterOnNestedObjectExecutable>(Constants.ComponentName.FilterOnNestedObject)
        ;
    
    services.AddHostedService<OrchestratorBackgroundService>();
});

var host = builder.Build();
await host.RunAsync();