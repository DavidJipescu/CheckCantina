using SolidPrinciples.Services.Abstractions;

namespace SolidPrinciples.Services;

public static class ButtonExtensions
{
    public static void Open(this IButton button)
    {
        while (!button.IsOn)
        {
            button.Toggle();
        }
    }
    
    public static void Close(this IButton button)
    {
        while (button.IsOn)
        {
            button.Toggle();
        }
    }
}