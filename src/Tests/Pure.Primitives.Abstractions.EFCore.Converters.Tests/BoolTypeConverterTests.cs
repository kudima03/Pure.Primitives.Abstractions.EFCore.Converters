using Pure.Primitives.Abstractions.Bool;
using Pure.Primitives.Bool;

namespace Pure.Primitives.Abstractions.EFCore.Converters.Tests;

public sealed record BoolTypeConverterTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ConvertToProvider(bool value)
    {
        Assert.Equal(
            value,
            new BoolTypeConverter().ConvertToProviderTyped(
                value ? new True() : new False()
            )
        );
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ConvertFromProvider(bool value)
    {
        Assert.Equal(
            value,
            new BoolTypeConverter().ConvertFromProviderTyped(value).BoolValue
        );
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void RoundTrip(bool value)
    {
        BoolTypeConverter converter = new BoolTypeConverter();

        IBool loaded = converter.ConvertFromProviderTyped(
            converter.ConvertToProviderTyped(value ? new True() : new False())
        );

        Assert.Equal(value, loaded.BoolValue);
    }
}
