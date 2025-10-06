using ConsoleAppUtil;
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();

services.AddScoped<MyScopedService>();
services.AddScoped<MyScopeDelegatingHandler>();

services.AddHttpClient<MyClient1>()
    .AddHttpMessageHandler<MyScopeDelegatingHandler>();

services.AddHttpClient<MyClient2>()
    .AddHttpMessageHandler< MyScopeDelegatingHandler>();

var sp = services.BuildServiceProvider();

for (int i = 0; i < 10; i++)
{
    var client1 = sp.GetRequiredService<MyClient1>();
    var client2 = sp.GetRequiredService<MyClient2>();

    var text1 = await client1.GetTextAsync();
    var text2 = await client2.GetTextAsync();

    Console.WriteLine(text1);
    Console.WriteLine();
    Console.WriteLine(text1);

    await Task.Delay(200);
}

Console.WriteLine("Fim da execução.");

