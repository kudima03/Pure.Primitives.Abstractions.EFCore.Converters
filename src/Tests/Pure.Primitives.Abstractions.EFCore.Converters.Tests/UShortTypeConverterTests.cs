using Pure.Primitives.Abstractions.Number;
using Pure.Primitives.Number;

namespace Pure.Primitives.Abstractions.EFCore.Converters.Tests;

public sealed record UShortTypeConverterTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(42)]
    [InlineData(ushort.MaxValue)]
    public void ConvertToProvider(ushort value)
    {
        Assert.Equal(
            value,
            new UShortTypeConverter().ConvertToProviderTyped(new UShort(value))
        );
    }

    [Theory]
    [InlineData(0)]
    [InlineData(42)]
    [InlineData(ushort.MaxValue)]
    public void ConvertFromProvider(ushort value)
    {
        Assert.Equal(
            value,
            new UShortTypeConverter().ConvertFromProviderTyped(value).NumberValue
        );
    }

    [Theory]
    [InlineData(0)]
    [InlineData(42)]
    [InlineData(ushort.MaxValue)]
    public void RoundTrip(ushort value)
    {
        UShortTypeConverter converter = new UShortTypeConverter();

        INumber<ushort> loaded = converter.ConvertFromProviderTyped(
            converter.ConvertToProviderTyped(new UShort(value))
        );

        Assert.Equal(value, loaded.NumberValue);
    }
}
