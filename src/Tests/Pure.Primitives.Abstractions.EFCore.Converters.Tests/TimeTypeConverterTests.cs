using Pure.Primitives.Abstractions.Time;
using Pure.Primitives.Number;

namespace Pure.Primitives.Abstractions.EFCore.Converters.Tests;

public sealed record TimeTypeConverterTests
{
    public static TheoryData<TimeOnly> Values =>
        [
            TimeOnly.MinValue,
            new TimeOnly(10, 30, 15, 500, 123).Add(TimeSpan.FromTicks(7)),
            TimeOnly.MaxValue,
        ];

    [Theory]
    [MemberData(nameof(Values))]
    public void ConvertToProvider(TimeOnly value)
    {
        Assert.Equal(
            value,
            new TimeTypeConverter().ConvertToProviderTyped(
                new Primitives.Time.Time(value)
            )
        );
    }

    [Theory]
    [MemberData(nameof(Values))]
    public void ConvertFromProvider(TimeOnly value)
    {
        ITime time = new TimeTypeConverter().ConvertFromProviderTyped(value);

        Assert.Equal(value.Hour, time.Hour.NumberValue);
        Assert.Equal(value.Minute, time.Minute.NumberValue);
        Assert.Equal(value.Second, time.Second.NumberValue);
        Assert.Equal(value.Millisecond, time.Millisecond.NumberValue);
        Assert.Equal(value.Microsecond, time.Microsecond.NumberValue);
        Assert.Equal(value.Nanosecond, time.Nanosecond.NumberValue);
    }

    [Theory]
    [MemberData(nameof(Values))]
    public void RoundTrip(TimeOnly value)
    {
        TimeTypeConverter converter = new TimeTypeConverter();

        Assert.Equal(
            value,
            converter.ConvertToProviderTyped(converter.ConvertFromProviderTyped(value))
        );
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(99, 0)]
    [InlineData(100, 1)]
    [InlineData(123, 1)]
    [InlineData(789, 7)]
    [InlineData(999, 9)]
    public void RoundNanosecondDownToTicks(ushort nanosecond, int expectedTicks)
    {
        Assert.Equal(
            new TimeOnly(10, 30, 15, 500, 123).Add(TimeSpan.FromTicks(expectedTicks)),
            new TimeTypeConverter().ConvertToProviderTyped(
                new UnvalidatedDateTime
                {
                    Hour = new UShort(10),
                    Minute = new UShort(30),
                    Second = new UShort(15),
                    Millisecond = new UShort(500),
                    Microsecond = new UShort(123),
                    Nanosecond = new UShort(nanosecond),
                }
            )
        );
    }

    [Fact]
    public void NotWrapOnLastNanosecond()
    {
        Assert.Equal(
            TimeOnly.MaxValue,
            new TimeTypeConverter().ConvertToProviderTyped(
                new UnvalidatedDateTime
                {
                    Hour = new UShort(23),
                    Minute = new UShort(59),
                    Second = new UShort(59),
                    Millisecond = new UShort(999),
                    Microsecond = new UShort(999),
                    Nanosecond = new UShort(999),
                }
            )
        );
    }

    [Theory]
    [InlineData(1000)]
    [InlineData(1001)]
    [InlineData(ushort.MaxValue)]
    public void ThrowExceptionOnInvalidNanosecond(ushort nanosecond)
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() =>
            new TimeTypeConverter().ConvertToProviderTyped(
                new UnvalidatedDateTime { Nanosecond = new UShort(nanosecond) }
            )
        );

        Assert.Contains("Nanosecond", exception.Message);
    }

    [Theory]
    [InlineData(24, 0, 0, 0, 0)]
    [InlineData(0, 60, 0, 0, 0)]
    [InlineData(0, 0, 60, 0, 0)]
    [InlineData(0, 0, 0, 1000, 0)]
    [InlineData(0, 0, 0, 0, 1000)]
    public void ThrowExceptionOnInvalidComponent(
        ushort hour,
        ushort minute,
        ushort second,
        ushort millisecond,
        ushort microsecond
    )
    {
        _ = Assert.Throws<ArgumentOutOfRangeException>(() =>
            new TimeTypeConverter().ConvertToProviderTyped(
                new UnvalidatedDateTime
                {
                    Hour = new UShort(hour),
                    Minute = new UShort(minute),
                    Second = new UShort(second),
                    Millisecond = new UShort(millisecond),
                    Microsecond = new UShort(microsecond),
                }
            )
        );
    }
}
