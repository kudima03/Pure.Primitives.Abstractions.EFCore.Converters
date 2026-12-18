using Pure.Primitives.Abstractions.DateTime;
using Pure.Primitives.Abstractions.Number;
using Pure.Primitives.Number;

namespace Pure.Primitives.Abstractions.EFCore.Converters.Tests;

internal sealed record UnvalidatedDateTime : IDateTime
{
    public INumber<ushort> Day { get; init; } = new UShort(1);

    public INumber<ushort> Month { get; init; } = new UShort(1);

    public INumber<ushort> Year { get; init; } = new UShort(1);

    public INumber<ushort> Hour { get; init; } = new UShort(0);

    public INumber<ushort> Minute { get; init; } = new UShort(0);

    public INumber<ushort> Second { get; init; } = new UShort(0);

    public INumber<ushort> Millisecond { get; init; } = new UShort(0);

    public INumber<ushort> Microsecond { get; init; } = new UShort(0);

    public INumber<ushort> Nanosecond { get; init; } = new UShort(0);
}
