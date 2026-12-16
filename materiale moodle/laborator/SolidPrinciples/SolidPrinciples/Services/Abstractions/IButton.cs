namespace SolidPrinciples.Services.Abstractions;

public interface IButton
{
    public string State { get; }
    public bool IsOn { get; }
    public void Toggle();
}