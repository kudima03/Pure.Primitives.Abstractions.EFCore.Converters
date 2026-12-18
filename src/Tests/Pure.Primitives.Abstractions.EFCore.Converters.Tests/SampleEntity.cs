using Pure.Primitives.Abstractions.Bool;
using Pure.Primitives.Abstractions.Char;
using Pure.Primitives.Abstractions.Date;
using Pure.Primitives.Abstractions.DateTime;
using Pure.Primitives.Abstractions.DayOfWeek;
using Pure.Primitives.Abstractions.Guid;
using Pure.Primitives.Abstractions.Number;
using Pure.Primitives.Abstractions.String;
using Pure.Primitives.Abstractions.Time;

namespace Pure.Primitives.Abstractions.EFCore.Converters.Tests;

internal sealed record SampleEntity
{
    public required int Id { get; init; }

    public required IBool Bool { get; init; }

    public required IChar Char { get; init; }

    public required IString String { get; init; }

    public required IGuid Guid { get; init; }

    public required IDate Date { get; init; }

    public required ITime Time { get; init; }

    public required IDateTime DateTime { get; init; }

    public required IDayOfWeek DayOfWeek { get; init; }

    public required INumber<int> Int { get; init; }

    public required INumber<long> Long { get; init; }

    public required INumber<short> Short { get; init; }

    public required INumber<uint> UInt { get; init; }

    public required INumber<ulong> ULong { get; init; }

    public required INumber<ushort> UShort { get; init; }

    public required INumber<float> Float { get; init; }

    public required INumber<double> Double { get; init; }

    public required INumber<decimal> Decimal { get; init; }
}
