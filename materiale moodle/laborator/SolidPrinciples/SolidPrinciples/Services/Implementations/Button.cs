using SolidPrinciples.Services.Abstractions;

namespace SolidPrinciples.Services.Implementations;

public class Button : IButton
{
    public string State => IsOn ? "On" : "Off";
    public bool IsOn { get; private set; }
    public void Toggle() => IsOn = !IsOn;
}