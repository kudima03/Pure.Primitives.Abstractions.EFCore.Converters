using Pure.Primitives.Abstractions.Char;

namespace Pure.Primitives.Abstractions.EFCore.Converters.Tests;

public sealed record CharTypeConverterTests
{
    [Theory]
    [InlineData(char.MinValue)]
    [InlineData('A')]
    [InlineData('Я')]
    [InlineData(char.MaxValue)]
    public void ConvertToProvider(char value)
    {
        Assert.Equal(
            value,
            new CharTypeConverter().ConvertToProviderTyped(
                new Primitives.Char.Char(value)
            )
        );
    }

    [Theory]
    [InlineData(char.MinValue)]
    [InlineData('A')]
    [InlineData('Я')]
    [InlineData(char.MaxValue)]
    public void ConvertFromProvider(char value)
    {
        Assert.Equal(
            value,
            new CharTypeConverter().ConvertFromProviderTyped(value).CharValue
        );
    }

    [Theory]
    [InlineData(char.MinValue)]
    [InlineData('A')]
    [InlineData('Я')]
    [InlineData(char.MaxValue)]
    public void RoundTrip(char value)
    {
        CharTypeConverter converter = new CharTypeConverter();

        IChar loaded = converter.ConvertFromProviderTyped(
            converter.ConvertToProviderTyped(new Primitives.Char.Char(value))
        );

        Assert.Equal(value, loaded.CharValue);
    }
}
