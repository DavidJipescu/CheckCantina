using Microsoft.Extensions.DependencyInjection;
using SolidPrinciples.Services;
using SolidPrinciples.Services.Abstractions;
using SolidPrinciples.Services.Implementations;

namespace SolidPrinciples;

internal static class Program
{
    public static async Task Main()
    {
        var serviceCollection = new ServiceCollection();
        Console.WriteLine("Select the button type:");
        var line = Console.ReadLine();
        if (line == "fancy")
        {
            serviceCollection.AddScoped<IButton, FancyButton>();
        }
        else
        {
            serviceCollection.AddScoped<IButton, Button>();
        }
        
        Console.WriteLine("Select the lamp type:");
        line = Console.ReadLine();
        if (line == "fancy")
        {
            serviceCollection.AddScoped<ILamp, FancyLamp>();
        }
        else
        {
            serviceCollection.AddScoped<ILamp, Lamp>();
        }
        
        var serviceProvider = serviceCollection.BuildServiceProvider();

        var button = serviceProvider.GetRequiredService<IButton>();
        var lamp = serviceProvider.GetRequiredService<ILamp>();

        var cancellationTokenSource = new CancellationTokenSource();
        var cancellationToken = cancellationTokenSource.Token;
        
        var read = Task.Run(() =>
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                line = Console.ReadLine();

                switch (line)
                {
                    case "toggle":
                        button.Toggle();
                        break;
                    case "open":
                        button.Open();
                        break;
                    case "close":
                        button.Close();
                        break;
                    case "exit":
                        cancellationTokenSource.Cancel();
                        break;
                }
            }
            
        }, CancellationToken.None);

        var observer = Task.Run(async () =>
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                lamp.Observe();

                try
                {
                    await Task.Delay(TimeSpan.FromSeconds(3), cancellationToken);
                }
                catch (TaskCanceledException)
                {
                    Console.WriteLine("Shutting down...");
                }
            }
        }, CancellationToken.None);

        await read;
        await observer;
    }
}