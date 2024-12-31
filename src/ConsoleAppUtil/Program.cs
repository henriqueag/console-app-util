using ConsoleAppUtil;
using Serilog;

var builder = Host.CreateDefaultBuilder(args);

builder.ConfigureServices((ctx, services) =>
{
    services.AddSerilog(logger => logger.ReadFrom.Configuration(ctx.Configuration));
   
    services.AddHostedService<OrchestratorBackgroundService>();
});

var host = builder.Build();
await host.RunAsync();