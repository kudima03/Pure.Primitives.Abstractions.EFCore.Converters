using Pure.Primitives.Abstractions.Number;
using Pure.Primitives.Number;

namespace Pure.Primitives.Abstractions.EFCore.Converters.Tests;

public sealed record UIntTypeConverterTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(42)]
    [InlineData(uint.MaxValue)]
    public void ConvertToProvider(uint value)
    {
        Assert.Equal(
            value,
            new UIntTypeConverter().ConvertToProviderTyped(new UInt(value))
        );
    }

    [Theory]
    [InlineData(0)]
    [InlineData(42)]
    [InlineData(uint.MaxValue)]
    public void ConvertFromProvider(uint value)
    {
        Assert.Equal(
            value,
            new UIntTypeConverter().ConvertFromProviderTyped(value).NumberValue
        );
    }

    [Theory]
    [InlineData(0)]
    [InlineData(42)]
    [InlineData(uint.MaxValue)]
    public void RoundTrip(uint value)
    {
        UIntTypeConverter converter = new UIntTypeConverter();

        INumber<uint> loaded = converter.ConvertFromProviderTyped(
            converter.ConvertToProviderTyped(new UInt(value))
        );

        Assert.Equal(value, loaded.NumberValue);
    }
}
