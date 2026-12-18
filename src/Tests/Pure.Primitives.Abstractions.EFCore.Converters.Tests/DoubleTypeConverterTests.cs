using Pure.Primitives.Abstractions.Number;

namespace Pure.Primitives.Abstractions.EFCore.Converters.Tests;

public sealed record DoubleTypeConverterTests
{
    [Theory]
    [InlineData(double.NegativeInfinity)]
    [InlineData(double.MinValue)]
    [InlineData(-0.1D)]
    [InlineData(0D)]
    [InlineData(double.Epsilon)]
    [InlineData(0.1D)]
    [InlineData(double.MaxValue)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NaN)]
    public void ConvertToProvider(double value)
    {
        Assert.Equal(
            value,
            new DoubleTypeConverter().ConvertToProviderTyped(
                new Primitives.Number.Double(value)
            )
        );
    }

    [Theory]
    [InlineData(double.NegativeInfinity)]
    [InlineData(double.MinValue)]
    [InlineData(-0.1D)]
    [InlineData(0D)]
    [InlineData(double.Epsilon)]
    [InlineData(0.1D)]
    [InlineData(double.MaxValue)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NaN)]
    public void ConvertFromProvider(double value)
    {
        Assert.Equal(
            value,
            new DoubleTypeConverter().ConvertFromProviderTyped(value).NumberValue
        );
    }

    [Theory]
    [InlineData(double.NegativeInfinity)]
    [InlineData(double.MinValue)]
    [InlineData(-0.1D)]
    [InlineData(0D)]
    [InlineData(double.Epsilon)]
    [InlineData(0.1D)]
    [InlineData(double.MaxValue)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NaN)]
    public void RoundTrip(double value)
    {
        DoubleTypeConverter converter = new DoubleTypeConverter();

        INumber<double> loaded = converter.ConvertFromProviderTyped(
            converter.ConvertToProviderTyped(new Primitives.Number.Double(value))
        );

        Assert.Equal(value, loaded.NumberValue);
    }
}
