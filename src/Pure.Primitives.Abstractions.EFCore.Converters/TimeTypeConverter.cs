using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Pure.Primitives.Abstractions.Time;

namespace Pure.Primitives.Abstractions.EFCore.Converters;

public sealed class TimeTypeConverter : ValueConverter<ITime, TimeOnly>
{
    // EF Core copies these expressions into compiled models, so they can only use public
    // members. Primitives.Time.Time is here because it rejects a nanosecond above 999.
    public TimeTypeConverter()
        : base(
            x => new TimeOnly(
                x.Hour.NumberValue,
                x.Minute.NumberValue,
                x.Second.NumberValue,
                x.Millisecond.NumberValue,
                x.Microsecond.NumberValue
            ).Add(
                TimeSpan.FromTicks(
                    new Primitives.Time.Time(
                        x.Hour,
                        x.Minute,
                        x.Second,
                        x.Millisecond,
                        x.Microsecond,
                        x.Nanosecond
                    ).Nanosecond.NumberValue / TimeSpan.NanosecondsPerTick
                )
            ),
            x => new Primitives.Time.Time(x)
        )
    { }
}
