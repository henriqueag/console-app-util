using Serilog;
using TcpWorkerService;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddSerilog((sp, logger) 
    => logger.ReadFrom.Configuration(sp.GetRequiredService<IConfiguration>())
);

builder.Services
    .AddHostedService<TcpServer>()
    //.AddHostedService<TcpClientWorker>()
    ;

var host = builder.Build();
host.Run();