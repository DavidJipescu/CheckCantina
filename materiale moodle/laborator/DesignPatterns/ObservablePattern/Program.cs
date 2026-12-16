namespace ObservablePattern;

internal static class Program
{
    internal static async Task Main()
    {        
        var cancellationTokenSource = new CancellationTokenSource();
        var cancellationToken = cancellationTokenSource.Token;

        // TODO: Creati obiectele pentru observabil si observator, apoi abonati observatorul
        var observable = new InputLogObservable();
        var observer = new InputLogger();
        var observer2 = new InputLogger();
        observable.Subscribe(observer.AddLog);
        observable.Subscribe(e => observer2.AddLog(e + " " + e));
        
        var read = Task.Run(() =>
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                var line = Console.ReadLine();

                if (line == "exit")
                {
                    cancellationTokenSource.Cancel();
                }
                else
                {
                    // TODO: Trimiteti linia citita catre obsevabil 
                    observable.Log(line ?? "");
                }
            }
            
        }, CancellationToken.None);
        
        await read;
        
        // TODO: Printati continutul din observator
        Console.WriteLine("The log is:");
        Console.WriteLine(observer.Log);
        Console.WriteLine(observer2.Log);
    }
}