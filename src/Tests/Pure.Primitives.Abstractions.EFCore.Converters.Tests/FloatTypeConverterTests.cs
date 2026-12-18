using Pure.Primitives.Abstractions.Number;
using Pure.Primitives.Number;

namespace Pure.Primitives.Abstractions.EFCore.Converters.Tests;

public sealed record FloatTypeConverterTests
{
    [Theory]
    [InlineData(float.NegativeInfinity)]
    [InlineData(float.MinValue)]
    [InlineData(-0.1F)]
    [InlineData(0F)]
    [InlineData(float.Epsilon)]
    [InlineData(0.1F)]
    [InlineData(float.MaxValue)]
    [InlineData(float.PositiveInfinity)]
    [InlineData(float.NaN)]
    public void ConvertToProvider(float value)
    {
        Assert.Equal(
            value,
            new FloatTypeConverter().ConvertToProviderTyped(new Float(value))
        );
    }

    [Theory]
    [InlineData(float.NegativeInfinity)]
    [InlineData(float.MinValue)]
    [InlineData(-0.1F)]
    [InlineData(0F)]
    [InlineData(float.Epsilon)]
    [InlineData(0.1F)]
    [InlineData(float.MaxValue)]
    [InlineData(float.PositiveInfinity)]
    [InlineData(float.NaN)]
    public void ConvertFromProvider(float value)
    {
        Assert.Equal(
            value,
            new FloatTypeConverter().ConvertFromProviderTyped(value).NumberValue
        );
    }

    [Theory]
    [InlineData(float.NegativeInfinity)]
    [InlineData(float.MinValue)]
    [InlineData(-0.1F)]
    [InlineData(0F)]
    [InlineData(float.Epsilon)]
    [InlineData(0.1F)]
    [InlineData(float.MaxValue)]
    [InlineData(float.PositiveInfinity)]
    [InlineData(float.NaN)]
    public void RoundTrip(float value)
    {
        FloatTypeConverter converter = new FloatTypeConverter();

        INumber<float> loaded = converter.ConvertFromProviderTyped(
            converter.ConvertToProviderTyped(new Float(value))
        );

        Assert.Equal(value, loaded.NumberValue);
    }
}
