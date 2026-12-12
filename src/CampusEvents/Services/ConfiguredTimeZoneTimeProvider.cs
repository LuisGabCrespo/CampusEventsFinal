namespace CampusEvents.Services;

// SRS 2.5: the application uses a single application time zone chosen for the course environment.
// Wall-clock comparisons use GetLocalNow(), so overriding LocalTimeZone sets that zone regardless of the host OS (Azure defaults to UTC).
public sealed class ConfiguredTimeZoneTimeProvider : TimeProvider
{
    private readonly TimeZoneInfo _zone;

    public ConfiguredTimeZoneTimeProvider(TimeZoneInfo zone) => _zone = zone;

    public override TimeZoneInfo LocalTimeZone => _zone;
}
