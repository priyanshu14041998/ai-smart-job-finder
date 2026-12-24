using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace JobFinder.Infrastructure.Persistence;

/// <summary>
/// datetime2 has no time zone, so values come back with Kind=Unspecified and would be serialized without "Z",
/// which browsers then read as local time. This restores Kind=Utc.
/// </summary>
public class UtcDateTimeConverter()
    : ValueConverter<DateTime, DateTime>(v => v, v => DateTime.SpecifyKind(v, DateTimeKind.Utc));
