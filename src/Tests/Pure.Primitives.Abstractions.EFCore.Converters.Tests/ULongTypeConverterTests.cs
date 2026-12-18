using Pure.Primitives.Abstractions.Number;
using Pure.Primitives.Number;

namespace Pure.Primitives.Abstractions.EFCore.Converters.Tests;

public sealed record ULongTypeConverterTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(42)]
    [InlineData(ulong.MaxValue)]
    public void ConvertToProvider(ulong value)
    {
        Assert.Equal(
            value,
            new ULongTypeConverter().ConvertToProviderTyped(new ULong(value))
        );
    }

    [Theory]
    [InlineData(0)]
    [InlineData(42)]
    [InlineData(ulong.MaxValue)]
    public void ConvertFromProvider(ulong value)
    {
        Assert.Equal(
            value,
            new ULongTypeConverter().ConvertFromProviderTyped(value).NumberValue
        );
    }

    [Theory]
    [InlineData(0)]
    [InlineData(42)]
    [InlineData(ulong.MaxValue)]
    public void RoundTrip(ulong value)
    {
        ULongTypeConverter converter = new ULongTypeConverter();

        INumber<ulong> loaded = converter.ConvertFromProviderTyped(
            converter.ConvertToProviderTyped(new ULong(value))
        );

        Assert.Equal(value, loaded.NumberValue);
    }
}
