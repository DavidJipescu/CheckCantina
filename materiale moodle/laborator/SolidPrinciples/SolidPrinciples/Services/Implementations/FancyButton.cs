using SolidPrinciples.Services.Abstractions;

namespace SolidPrinciples.Services.Implementations;

public class FancyButton : IButton
{
    public string State { get; private set; } = "Off";

    public bool IsOn => State != "Off";

    public void Toggle()
    {
        switch (State)
        {
            case "Off":
                State = "On Red";
                break;
            case "On Red":
                State = "On Green";
                break;
            default:
                State = "Off";
                break;
        }
    }
}