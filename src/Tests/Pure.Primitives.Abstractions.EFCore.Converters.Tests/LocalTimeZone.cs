using System.Runtime.CompilerServices;

namespace Pure.Primitives.Abstractions.EFCore.Converters.Tests;

internal static class LocalTimeZone
{
    // CI runs in UTC, where a mix-up of UTC and local time goes unnoticed.
    // On Windows, .NET ignores TZ and keeps the system time zone.
    [ModuleInitializer]
    internal static void DifferFromUtc()
    {
        Environment.SetEnvironmentVariable("TZ", "Etc/GMT-14");
        TimeZoneInfo.ClearCachedData();
    }
}
