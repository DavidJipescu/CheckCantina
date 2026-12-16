using FactoryPattern.Services.Abstractions;
using FactoryPattern.Services.Implementations;

namespace FactoryPattern.Factories;

public static class StaticStorageFactory
{
    public static IStorage? MakeStorage(string? config) =>
        config switch
        {
            "inmemory" => new InMemoryStorage(),
            "file" => new FileStorage(),
            _ => null
        };
}