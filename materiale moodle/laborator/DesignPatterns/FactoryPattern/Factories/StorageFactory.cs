using FactoryPattern.Services.Abstractions;
using FactoryPattern.Services.Implementations;

namespace FactoryPattern.Factories;

public class StorageFactory(string? config)
{
    public IStorage? MakeStorage() =>
        config switch
        {
            "inmemory" => new InMemoryStorage(),
            "file" => new FileStorage(),
            _ => null
        };
}