using SolidPrinciples.Services.Abstractions;

namespace SolidPrinciples.Services.Implementations;

public class FancyLamp(IButton button) : ILamp
{
    public void Observe() => Console.WriteLine("The fancy lamp is {0}!", button.State);
}