using ConsoleAppUtil;
using ConsoleAppUtil.Cryptography;
using ConsoleAppUtil.InheritanceEfCore;
using Serilog;

var builder = Host.CreateDefaultBuilder(args);

builder.ConfigureServices((ctx, services) =>
{
    services.AddSerilog(logger => logger.ReadFrom.Configuration(ctx.Configuration));
    
    services
        .AddKeyedSingleton<IExecutable, CryptographyExecutable>(Constants.ComponentName.Cryptography)
        .AddKeyedSingleton<IExecutable, InheritanceEfCoreExecutable>(Constants.ComponentName.InheritanceEfCore);

    services.AddHostedService<OrchestratorBackgroundService>();
});

var host = builder.Build();
await host.RunAsync();