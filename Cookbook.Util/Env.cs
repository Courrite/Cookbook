namespace Cookbook.Util;

public static class Env
{
    public static string? Get(string name)
    {
        return Environment.GetEnvironmentVariable(name);
    }

    public static string GetRequired(string name)
    {
        string? variable = Environment.GetEnvironmentVariable(name);
        if (string.IsNullOrEmpty(variable))
        {
            throw new InvalidOperationException($"Could not find environment variable {name}.");
        }

        return variable;
    }
}