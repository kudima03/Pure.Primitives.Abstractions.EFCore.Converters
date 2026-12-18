using Pure.Primitives.Abstractions.Number;

namespace Pure.Primitives.Abstractions.EFCore.Converters.Tests;

public sealed record DecimalTypeConverterTests
{
    public static TheoryData<decimal> Values =>
        [
            decimal.MinValue,
            -0.1M,
            0M,
            0.0000000000000000000000000001M,
            79228162514264.337593543950335M,
            decimal.MaxValue,
        ];

    [Theory]
    [MemberData(nameof(Values))]
    public void ConvertToProvider(decimal value)
    {
        Assert.Equal(
            value,
            new DecimalTypeConverter().ConvertToProviderTyped(
                new Primitives.Number.Decimal(value)
            )
        );
    }

    [Theory]
    [MemberData(nameof(Values))]
    public void ConvertFromProvider(decimal value)
    {
        Assert.Equal(
            value,
            new DecimalTypeConverter().ConvertFromProviderTyped(value).NumberValue
        );
    }

    [Theory]
    [MemberData(nameof(Values))]
    public void RoundTrip(decimal value)
    {
        DecimalTypeConverter converter = new DecimalTypeConverter();

        INumber<decimal> loaded = converter.ConvertFromProviderTyped(
            converter.ConvertToProviderTyped(new Primitives.Number.Decimal(value))
        );

        Assert.Equal(value, loaded.NumberValue);
    }
}
