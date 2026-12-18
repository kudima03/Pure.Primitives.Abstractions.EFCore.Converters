using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Pure.Primitives.Abstractions.DateTime;

namespace Pure.Primitives.Abstractions.EFCore.Converters;

public sealed class DateTimeTypeConverter : ValueConverter<IDateTime, System.DateTime>
{
    // EF Core copies these expressions into compiled models, so they can only use public
    // members. Primitives.Time.Time is here because it rejects a nanosecond above 999.
    public DateTimeTypeConverter()
        : base(
            x => new System.DateTime(
                x.Year.NumberValue,
                x.Month.NumberValue,
                x.Day.NumberValue,
                x.Hour.NumberValue,
                x.Minute.NumberValue,
                x.Second.NumberValue,
                x.Millisecond.NumberValue,
                x.Microsecond.NumberValue,
                DateTimeKind.Utc
            ).AddTicks(
                new Primitives.Time.Time(
                    x.Hour,
                    x.Minute,
                    x.Second,
                    x.Millisecond,
                    x.Microsecond,
                    x.Nanosecond
                ).Nanosecond.NumberValue / TimeSpan.NanosecondsPerTick
            ),
            x => new Primitives.DateTime.DateTime(
                new Primitives.Date.Date(
                    DateOnly.FromDateTime(
                        x.Kind == DateTimeKind.Local ? x.ToUniversalTime() : x
                    )
                ),
                new Primitives.Time.Time(
                    TimeOnly.FromDateTime(
                        x.Kind == DateTimeKind.Local ? x.ToUniversalTime() : x
                    )
                )
            )
        )
    { }
}
