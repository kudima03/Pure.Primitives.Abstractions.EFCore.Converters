using Pure.Primitives.Abstractions.DateTime;
using Pure.Primitives.Number;

namespace Pure.Primitives.Abstractions.EFCore.Converters.Tests;

public sealed record DateTimeTypeConverterTests
{
    public static TheoryData<System.DateTime> Values =>
        [
            System.DateTime.MinValue,
            new System.DateTime(2024, 2, 29, 10, 30, 15, 500, 123).AddTicks(7),
            System.DateTime.MaxValue,
        ];

    [Theory]
    [MemberData(nameof(Values))]
    public void ConvertToProvider(System.DateTime value)
    {
        Assert.Equal(
            value,
            new DateTimeTypeConverter().ConvertToProviderTyped(
                new Primitives.DateTime.DateTime(
                    new Primitives.Date.Date(DateOnly.FromDateTime(value)),
                    new Primitives.Time.Time(TimeOnly.FromDateTime(value))
                )
            )
        );
    }

    [Fact]
    public void ConvertToUtcKind()
    {
        Assert.Equal(
            DateTimeKind.Utc,
            new DateTimeTypeConverter()
                .ConvertToProviderTyped(new UnvalidatedDateTime())
                .Kind
        );
    }

    [Theory]
    [MemberData(nameof(Values))]
    public void ConvertFromProviderUnspecifiedKindUnchanged(System.DateTime value)
    {
        AssertComponents(
            value,
            new DateTimeTypeConverter().ConvertFromProviderTyped(
                System.DateTime.SpecifyKind(value, DateTimeKind.Unspecified)
            )
        );
    }

    [Theory]
    [MemberData(nameof(Values))]
    public void ConvertFromProviderUtcKindUnchanged(System.DateTime value)
    {
        AssertComponents(
            value,
            new DateTimeTypeConverter().ConvertFromProviderTyped(
                System.DateTime.SpecifyKind(value, DateTimeKind.Utc)
            )
        );
    }

    [Fact]
    public void ConvertFromProviderLocalKindToUtc()
    {
        System.DateTime utc = new System.DateTime(
            2026,
            12,
            17,
            20,
            30,
            15,
            500,
            123,
            DateTimeKind.Utc
        ).AddTicks(7);

        AssertComponents(
            utc,
            new DateTimeTypeConverter().ConvertFromProviderTyped(utc.ToLocalTime())
        );
    }

    [Theory]
    [MemberData(nameof(Values))]
    public void RoundTrip(System.DateTime value)
    {
        DateTimeTypeConverter converter = new DateTimeTypeConverter();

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
            new System.DateTime(2026, 12, 18, 10, 30, 15, 500, 123).AddTicks(
                expectedTicks
            ),
            new DateTimeTypeConverter().ConvertToProviderTyped(
                new UnvalidatedDateTime
                {
                    Day = new UShort(18),
                    Month = new UShort(12),
                    Year = new UShort(2026),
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
    public void NotOverflowOnLastNanosecond()
    {
        Assert.Equal(
            System.DateTime.MaxValue,
            new DateTimeTypeConverter().ConvertToProviderTyped(
                new UnvalidatedDateTime
                {
                    Day = new UShort(31),
                    Month = new UShort(12),
                    Year = new UShort(9999),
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
            new DateTimeTypeConverter().ConvertToProviderTyped(
                new UnvalidatedDateTime { Nanosecond = new UShort(nanosecond) }
            )
        );

        Assert.Contains("Nanosecond", exception.Message);
    }

    [Theory]
    [InlineData(0, 1, 1)]
    [InlineData(30, 2, 2024)]
    [InlineData(1, 0, 1)]
    [InlineData(1, 13, 1)]
    [InlineData(1, 1, 0)]
    [InlineData(1, 1, 10000)]
    public void ThrowExceptionOnInvalidDateComponent(
        ushort day,
        ushort month,
        ushort year
    )
    {
        _ = Assert.Throws<ArgumentOutOfRangeException>(() =>
            new DateTimeTypeConverter().ConvertToProviderTyped(
                new UnvalidatedDateTime
                {
                    Day = new UShort(day),
                    Month = new UShort(month),
                    Year = new UShort(year),
                }
            )
        );
    }

    [Theory]
    [InlineData(24, 0, 0, 0, 0)]
    [InlineData(0, 60, 0, 0, 0)]
    [InlineData(0, 0, 60, 0, 0)]
    [InlineData(0, 0, 0, 1000, 0)]
    [InlineData(0, 0, 0, 0, 1000)]
    public void ThrowExceptionOnInvalidTimeComponent(
        ushort hour,
        ushort minute,
        ushort second,
        ushort millisecond,
        ushort microsecond
    )
    {
        _ = Assert.Throws<ArgumentOutOfRangeException>(() =>
            new DateTimeTypeConverter().ConvertToProviderTyped(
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

    private static void AssertComponents(System.DateTime expected, IDateTime actual)
    {
        Assert.Equal(expected.Day, actual.Day.NumberValue);
        Assert.Equal(expected.Month, actual.Month.NumberValue);
        Assert.Equal(expected.Year, actual.Year.NumberValue);
        Assert.Equal(expected.Hour, actual.Hour.NumberValue);
        Assert.Equal(expected.Minute, actual.Minute.NumberValue);
        Assert.Equal(expected.Second, actual.Second.NumberValue);
        Assert.Equal(expected.Millisecond, actual.Millisecond.NumberValue);
        Assert.Equal(expected.Microsecond, actual.Microsecond.NumberValue);
        Assert.Equal(expected.Nanosecond, actual.Nanosecond.NumberValue);
    }
}
