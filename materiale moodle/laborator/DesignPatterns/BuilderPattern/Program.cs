namespace BuilderPattern;

internal static class Program
{
    internal static void Main()
    {
        var builder = new MyStringBuilder();

        builder.Add("Ana")
            .AddWords([
                "are",
                "mere"
            ])
            .AddLine("Barnabas are banane")
            .AddLines([
                "Cecilia are cirese",
                "Dan are dude"
            ]);
        
        Console.Write(builder.Build());
    }
}