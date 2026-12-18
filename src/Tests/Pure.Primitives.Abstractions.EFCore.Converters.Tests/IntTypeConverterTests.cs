using Pure.Primitives.Abstractions.Number;
using Pure.Primitives.Number;

namespace Pure.Primitives.Abstractions.EFCore.Converters.Tests;

public sealed record IntTypeConverterTests
{
    [Theory]
    [InlineData(int.MinValue)]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(42)]
    [InlineData(int.MaxValue)]
    public void ConvertToProvider(int value)
    {
        Assert.Equal(
            value,
            new IntTypeConverter().ConvertToProviderTyped(new Int(value))
        );
    }

    [Theory]
    [InlineData(int.MinValue)]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(42)]
    [InlineData(int.MaxValue)]
    public void ConvertFromProvider(int value)
    {
        Assert.Equal(
            value,
            new IntTypeConverter().ConvertFromProviderTyped(value).NumberValue
        );
    }

    [Theory]
    [InlineData(int.MinValue)]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(42)]
    [InlineData(int.MaxValue)]
    public void RoundTrip(int value)
    {
        IntTypeConverter converter = new IntTypeConverter();

        INumber<int> loaded = converter.ConvertFromProviderTyped(
            converter.ConvertToProviderTyped(new Int(value))
        );

        Assert.Equal(value, loaded.NumberValue);
    }
}
