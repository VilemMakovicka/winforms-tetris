using Microsoft.Extensions.Configuration;

public static class ConfigurationBridge {
    private static IConfigurationRoot? configuration;

    private static IConfigurationRoot ReadConfiguration() {
        return new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
            .Build();
    }

    public static T? GetValue<T>(string key, T? defaultValue = default) {
        configuration ??= ReadConfiguration();
        return configuration.GetValue(key, defaultValue);
    }
}