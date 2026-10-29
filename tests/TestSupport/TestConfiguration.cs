using Microsoft.Extensions.Configuration;

namespace TestSupport;

public static class TestConfiguration
{
    public static IConfiguration Create(params (string Key, string? Value)[] values)
        => new ConfigurationBuilder()
            .AddInMemoryCollection(values.ToDictionary(v => v.Key, v => v.Value))
            .Build();
}
