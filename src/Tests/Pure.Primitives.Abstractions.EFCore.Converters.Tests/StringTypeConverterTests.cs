using Pure.Primitives.Abstractions.String;

namespace Pure.Primitives.Abstractions.EFCore.Converters.Tests;

public sealed record StringTypeConverterTests
{
    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("Hello, world")]
    [InlineData("line\r\n\ttab")]
    [InlineData("Привет, 世界 \U0001F600")]
    public void ConvertToProvider(string value)
    {
        Assert.Equal(
            value,
            new StringTypeConverter().ConvertToProviderTyped(
                new Primitives.String.String(value)
            )
        );
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("Hello, world")]
    [InlineData("line\r\n\ttab")]
    [InlineData("Привет, 世界 \U0001F600")]
    public void ConvertFromProvider(string value)
    {
        Assert.Equal(
            value,
            new StringTypeConverter().ConvertFromProviderTyped(value).TextValue
        );
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("Hello, world")]
    [InlineData("line\r\n\ttab")]
    [InlineData("Привет, 世界 \U0001F600")]
    public void RoundTrip(string value)
    {
        StringTypeConverter converter = new StringTypeConverter();

        IString loaded = converter.ConvertFromProviderTyped(
            converter.ConvertToProviderTyped(new Primitives.String.String(value))
        );

        Assert.Equal(value, loaded.TextValue);
    }
}
