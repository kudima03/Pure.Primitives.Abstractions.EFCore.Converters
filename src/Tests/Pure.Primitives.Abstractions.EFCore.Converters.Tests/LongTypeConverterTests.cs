using Pure.Primitives.Abstractions.Number;
using Pure.Primitives.Number;

namespace Pure.Primitives.Abstractions.EFCore.Converters.Tests;

public sealed record LongTypeConverterTests
{
    [Theory]
    [InlineData(long.MinValue)]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(42)]
    [InlineData(long.MaxValue)]
    public void ConvertToProvider(long value)
    {
        Assert.Equal(
            value,
            new LongTypeConverter().ConvertToProviderTyped(new Long(value))
        );
    }

    [Theory]
    [InlineData(long.MinValue)]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(42)]
    [InlineData(long.MaxValue)]
    public void ConvertFromProvider(long value)
    {
        Assert.Equal(
            value,
            new LongTypeConverter().ConvertFromProviderTyped(value).NumberValue
        );
    }

    [Theory]
    [InlineData(long.MinValue)]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(42)]
    [InlineData(long.MaxValue)]
    public void RoundTrip(long value)
    {
        LongTypeConverter converter = new LongTypeConverter();

        INumber<long> loaded = converter.ConvertFromProviderTyped(
            converter.ConvertToProviderTyped(new Long(value))
        );

        Assert.Equal(value, loaded.NumberValue);
    }
}
