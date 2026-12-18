using Pure.Primitives.Abstractions.Guid;

namespace Pure.Primitives.Abstractions.EFCore.Converters.Tests;

public sealed record GuidTypeConverterTests
{
    [Theory]
    [InlineData("00000000-0000-0000-0000-000000000000")]
    [InlineData("6f9619ff-8b86-d011-b42d-00cf4fc964ff")]
    [InlineData("ffffffff-ffff-ffff-ffff-ffffffffffff")]
    public void ConvertToProvider(string text)
    {
        System.Guid value = new System.Guid(text);
        Assert.Equal(
            value,
            new GuidTypeConverter().ConvertToProviderTyped(
                new Primitives.Guid.Guid(value)
            )
        );
    }

    [Theory]
    [InlineData("00000000-0000-0000-0000-000000000000")]
    [InlineData("6f9619ff-8b86-d011-b42d-00cf4fc964ff")]
    [InlineData("ffffffff-ffff-ffff-ffff-ffffffffffff")]
    public void ConvertFromProvider(string text)
    {
        System.Guid value = new System.Guid(text);
        Assert.Equal(
            value,
            new GuidTypeConverter().ConvertFromProviderTyped(value).GuidValue
        );
    }

    [Theory]
    [InlineData("00000000-0000-0000-0000-000000000000")]
    [InlineData("6f9619ff-8b86-d011-b42d-00cf4fc964ff")]
    [InlineData("ffffffff-ffff-ffff-ffff-ffffffffffff")]
    public void RoundTrip(string text)
    {
        System.Guid value = new System.Guid(text);
        GuidTypeConverter converter = new GuidTypeConverter();

        IGuid loaded = converter.ConvertFromProviderTyped(
            converter.ConvertToProviderTyped(new Primitives.Guid.Guid(value))
        );

        Assert.Equal(value, loaded.GuidValue);
    }
}
