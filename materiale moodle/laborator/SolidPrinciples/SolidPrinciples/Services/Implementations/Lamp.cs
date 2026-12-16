using SolidPrinciples.Services.Abstractions;

namespace SolidPrinciples.Services.Implementations;

public class Lamp(IButton button) : ILamp
{
    public void Observe() => Console.WriteLine("The lamp is {0}!", button.State);
}