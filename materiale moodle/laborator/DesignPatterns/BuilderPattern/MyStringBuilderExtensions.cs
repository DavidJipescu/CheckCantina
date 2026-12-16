namespace BuilderPattern;

public static class MyStringBuilderExtensions
{
    // Putem folosi primitive in metodele de extensie si sa implementam metode pentru necesitati specifice cu denumiri sugestive
    public static MyStringBuilder AddNewLine(this MyStringBuilder builder)
    {
        return builder.Add("\r\n");
    }

    public static MyStringBuilder AddWords(this MyStringBuilder builder, List<string> words)
    {
        foreach (var word in words)
        {
            builder.Add(" ").Add(word);
        }
        
        return builder;
    }

    public static MyStringBuilder AddLine(this MyStringBuilder builder, string line) => builder.AddNewLine().Add(line);

    public static MyStringBuilder AddLines(this MyStringBuilder builder, List<string> lines)
    {
        foreach (var line in lines)
        {
            builder.AddLine(line);
        }
        
        return builder;
    }
}