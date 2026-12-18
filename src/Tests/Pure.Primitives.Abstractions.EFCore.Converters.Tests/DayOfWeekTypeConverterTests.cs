using Pure.Primitives.Abstractions.DayOfWeek;
using Pure.Primitives.Abstractions.Number;
using Pure.Primitives.Number;

namespace Pure.Primitives.Abstractions.EFCore.Converters.Tests;

public sealed record DayOfWeekTypeConverterTests
{
    [Theory]
    [InlineData(1, System.DayOfWeek.Monday)]
    [InlineData(2, System.DayOfWeek.Tuesday)]
    [InlineData(3, System.DayOfWeek.Wednesday)]
    [InlineData(4, System.DayOfWeek.Thursday)]
    [InlineData(5, System.DayOfWeek.Friday)]
    [InlineData(6, System.DayOfWeek.Saturday)]
    [InlineData(7, System.DayOfWeek.Sunday)]
    public void ConvertToProvider(ushort dayNumber, System.DayOfWeek provider)
    {
        Assert.Equal(
            provider,
            new DayOfWeekTypeConverter().ConvertToProviderTyped(
                new UnvalidatedDayOfWeek(new UShort(dayNumber))
            )
        );
    }

    [Theory]
    [InlineData(1, System.DayOfWeek.Monday)]
    [InlineData(2, System.DayOfWeek.Tuesday)]
    [InlineData(3, System.DayOfWeek.Wednesday)]
    [InlineData(4, System.DayOfWeek.Thursday)]
    [InlineData(5, System.DayOfWeek.Friday)]
    [InlineData(6, System.DayOfWeek.Saturday)]
    [InlineData(7, System.DayOfWeek.Sunday)]
    public void ConvertFromProvider(ushort dayNumber, System.DayOfWeek provider)
    {
        Assert.Equal(
            dayNumber,
            new DayOfWeekTypeConverter()
                .ConvertFromProviderTyped(provider)
                .DayNumberValue.NumberValue
        );
    }

    [Theory]
    [InlineData(1, System.DayOfWeek.Monday)]
    [InlineData(2, System.DayOfWeek.Tuesday)]
    [InlineData(3, System.DayOfWeek.Wednesday)]
    [InlineData(4, System.DayOfWeek.Thursday)]
    [InlineData(5, System.DayOfWeek.Friday)]
    [InlineData(6, System.DayOfWeek.Saturday)]
    [InlineData(7, System.DayOfWeek.Sunday)]
    public void RoundTrip(ushort dayNumber, System.DayOfWeek provider)
    {
        DayOfWeekTypeConverter converter = new DayOfWeekTypeConverter();

        IDayOfWeek loaded = converter.ConvertFromProviderTyped(
            converter.ConvertToProviderTyped(
                new UnvalidatedDayOfWeek(new UShort(dayNumber))
            )
        );

        Assert.Equal(dayNumber, loaded.DayNumberValue.NumberValue);
        Assert.Equal(provider, converter.ConvertToProviderTyped(loaded));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(8)]
    public void ThrowExceptionOnInvalidDayNumber(ushort dayNumber)
    {
        _ = Assert.Throws<ArgumentOutOfRangeException>(() =>
            new DayOfWeekTypeConverter().ConvertToProviderTyped(
                new UnvalidatedDayOfWeek(new UShort(dayNumber))
            )
        );
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(7)]
    public void ThrowExceptionOnInvalidProviderValue(int value)
    {
        _ = Assert.Throws<ArgumentOutOfRangeException>(() =>
            new DayOfWeekTypeConverter().ConvertFromProviderTyped((System.DayOfWeek)value)
        );
    }

    private sealed record UnvalidatedDayOfWeek : IDayOfWeek
    {
        public UnvalidatedDayOfWeek(INumber<ushort> dayNumberValue)
        {
            DayNumberValue = dayNumberValue;
        }

        public INumber<ushort> DayNumberValue { get; }
    }
}
