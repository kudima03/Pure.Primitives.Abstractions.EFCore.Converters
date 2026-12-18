using Pure.Primitives.Abstractions.Number;
using Pure.Primitives.Number;

namespace Pure.Primitives.Abstractions.EFCore.Converters.Tests;

public sealed record ShortTypeConverterTests
{
    [Theory]
    [InlineData(short.MinValue)]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(42)]
    [InlineData(short.MaxValue)]
    public void ConvertToProvider(short value)
    {
        Assert.Equal(
            value,
            new ShortTypeConverter().ConvertToProviderTyped(new Short(value))
        );
    }

    [Theory]
    [InlineData(short.MinValue)]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(42)]
    [InlineData(short.MaxValue)]
    public void ConvertFromProvider(short value)
    {
        Assert.Equal(
            value,
            new ShortTypeConverter().ConvertFromProviderTyped(value).NumberValue
        );
    }

    [Theory]
    [InlineData(short.MinValue)]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(42)]
    [InlineData(short.MaxValue)]
    public void RoundTrip(short value)
    {
        ShortTypeConverter converter = new ShortTypeConverter();

        INumber<short> loaded = converter.ConvertFromProviderTyped(
            converter.ConvertToProviderTyped(new Short(value))
        );

        Assert.Equal(value, loaded.NumberValue);
    }
}
