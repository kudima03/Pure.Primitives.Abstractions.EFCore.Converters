using Pure.Primitives.Abstractions.Date;
using Pure.Primitives.Number;

namespace Pure.Primitives.Abstractions.EFCore.Converters.Tests;

public sealed record DateTypeConverterTests
{
    public static TheoryData<DateOnly> Values =>
        [DateOnly.MinValue, new DateOnly(2024, 2, 29), DateOnly.MaxValue];

    [Theory]
    [MemberData(nameof(Values))]
    public void ConvertToProvider(DateOnly value)
    {
        Assert.Equal(
            value,
            new DateTypeConverter().ConvertToProviderTyped(
                new Primitives.Date.Date(value)
            )
        );
    }

    [Theory]
    [MemberData(nameof(Values))]
    public void ConvertFromProvider(DateOnly value)
    {
        IDate date = new DateTypeConverter().ConvertFromProviderTyped(value);

        Assert.Equal(value.Day, date.Day.NumberValue);
        Assert.Equal(value.Month, date.Month.NumberValue);
        Assert.Equal(value.Year, date.Year.NumberValue);
    }

    [Theory]
    [MemberData(nameof(Values))]
    public void RoundTrip(DateOnly value)
    {
        DateTypeConverter converter = new DateTypeConverter();

        Assert.Equal(
            value,
            converter.ConvertToProviderTyped(converter.ConvertFromProviderTyped(value))
        );
    }

    [Theory]
    [InlineData(0, 1, 1)]
    [InlineData(30, 2, 2024)]
    [InlineData(1, 0, 1)]
    [InlineData(1, 13, 1)]
    [InlineData(1, 1, 0)]
    [InlineData(1, 1, 10000)]
    public void ThrowExceptionOnInvalidComponent(ushort day, ushort month, ushort year)
    {
        _ = Assert.Throws<ArgumentOutOfRangeException>(() =>
            new DateTypeConverter().ConvertToProviderTyped(
                new UnvalidatedDateTime
                {
                    Day = new UShort(day),
                    Month = new UShort(month),
                    Year = new UShort(year),
                }
            )
        );
    }
}
