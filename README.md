# Pure.Primitives.Abstractions.EFCore.Converters

EFCore `ValueConverter` implementations for **Pure.Primitives** types — map Pure primitive abstractions to their underlying .NET types for database storage.

[![.NET build & test](https://github.com/kudima03/Pure.Primitives.Abstractions.EFCore.Converters/actions/workflows/build-and-test.yml/badge.svg?branch=main)](https://github.com/kudima03/Pure.Primitives.Abstractions.EFCore.Converters/actions/workflows/build-and-test.yml)
[![Build and Deploy](https://github.com/kudima03/Pure.Primitives.Abstractions.EFCore.Converters/actions/workflows/publish-nuget.yml/badge.svg?branch=main)](https://github.com/kudima03/Pure.Primitives.Abstractions.EFCore.Converters/actions/workflows/publish-nuget.yml)
[![NuGet](https://img.shields.io/nuget/v/Pure.Primitives.Abstractions.EFCore.Converters)](https://www.nuget.org/packages/Pure.Primitives.Abstractions.EFCore.Converters)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

## Overview

`Pure.Primitives.Abstractions.EFCore.Converters` provides `ValueConverter<TModel, TProvider>` implementations for every type in the [`Pure.Primitives`](https://github.com/kudima03/Pure.Primitives) ecosystem. Each converter maps a Pure interface (e.g. `INumber<int>`, `IString`, `IDate`) to its corresponding .NET primitive (e.g. `int`, `string`, `DateOnly`) so that Entity Framework Core can persist Pure-typed domain properties without manual conversion.

## Converters

### Numeric

| Converter | Model type | Provider type |
|-----------|------------|---------------|
| `IntTypeConverter` | `INumber<int>` | `int` |
| `LongTypeConverter` | `INumber<long>` | `long` |
| `ShortTypeConverter` | `INumber<short>` | `short` |
| `UIntTypeConverter` | `INumber<uint>` | `uint` |
| `ULongTypeConverter` | `INumber<ulong>` | `ulong` |
| `UShortTypeConverter` | `INumber<ushort>` | `ushort` |
| `FloatTypeConverter` | `INumber<float>` | `float` |
| `DoubleTypeConverter` | `INumber<double>` | `double` |
| `DecimalTypeConverter` | `INumber<decimal>` | `decimal` |

### Other primitives

| Converter | Model type | Provider type |
|-----------|------------|---------------|
| `StringTypeConverter` | `IString` | `string` |
| `BoolTypeConverter` | `IBool` | `bool` |
| `CharTypeConverter` | `IChar` | `char` |
| `GuidTypeConverter` | `IGuid` | `Guid` |

### Date and time

| Converter | Model type | Provider type |
|-----------|------------|---------------|
| `DateTypeConverter` | `IDate` | `DateOnly` |
| `TimeTypeConverter` | `ITime` | `TimeOnly` |
| `DateTimeTypeConverter` | `IDateTime` | `DateTime` |
| `DayOfWeekTypeConverter` | `IDayOfWeek` | `DayOfWeek` |

All converters are in the `Pure.Primitives.Abstractions.EFCore.Converters` namespace.

#### `IDateTime` is a UTC instant

- **Saving:** `DateTimeTypeConverter` produces a `DateTime` with `DateTimeKind.Utc`.
- **Loading:** a value with `DateTimeKind.Utc` or `DateTimeKind.Unspecified` is taken as it is. A value with `DateTimeKind.Local`, which some providers return, is converted to UTC.

On PostgreSQL, Npgsql saves such values only to `timestamp with time zone`, which is its default column type for `DateTime`. Saving to a column that is explicitly mapped to `timestamp without time zone` fails, so such columns have to move to `timestamp with time zone`. Name the time zone of the stored values in the migration, otherwise PostgreSQL uses the time zone of the session:

```sql
ALTER TABLE "Events"
    ALTER COLUMN "OccurredAt" TYPE timestamp with time zone
    USING "OccurredAt" AT TIME ZONE 'UTC';
```

#### Time precision

.NET stores time in 100 ns ticks, so `TimeTypeConverter` and `DateTimeTypeConverter` round `Nanosecond` down to a multiple of 100: 789 ns becomes 700 ns. They never round up, so 23:59:59.999999 and 999 ns stays on the same day.

The column can be less precise than that. PostgreSQL stores whole microseconds, so `Nanosecond` is lost there.

#### Invalid values

`DateTypeConverter`, `TimeTypeConverter`, `DateTimeTypeConverter` and `DayOfWeekTypeConverter` throw `ArgumentException` (or the derived `ArgumentOutOfRangeException`) when a component is out of range, for example a `Nanosecond` above 999.

## Dependencies

- [`Pure.Primitives`](https://github.com/kudima03/Pure.Primitives/tree/4.1.0) — concrete implementations of `INumber<T>`, `IString`, `IBool`, `IChar`, `IDate`, `ITime`, `IDateTime`, `IGuid`, and `IDayOfWeek`

## Target Frameworks

- .NET 7
- .NET 8
- .NET 9
- .NET 10
- .NET 11

## Installation

```shell
dotnet add package Pure.Primitives.Abstractions.EFCore.Converters
```

## Usage

Register converters in your `DbContext.OnModelCreating`:

```csharp
using Pure.Primitives.Abstractions.EFCore.Converters;

protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<Order>()
        .Property(o => o.Quantity)
        .HasConversion(new IntTypeConverter());

    modelBuilder.Entity<Product>()
        .Property(p => p.Name)
        .HasConversion(new StringTypeConverter());

    modelBuilder.Entity<Event>()
        .Property(e => e.OccurredAt)
        .HasConversion(new DateTimeTypeConverter());
}
```

### Updating tracked entities

`Equals` throws `NotSupportedException` on `Pure.Primitives` types, and EF Core calls it to find out whether a property of a tracked entity has changed. If you assign new values to loaded entities, also pass a comparer from [`Pure.Primitives.Abstractions.EFCore.ValueComparers`](https://github.com/kudima03/Pure.Primitives.Abstractions.EFCore.ValueComparers):

```csharp
modelBuilder.Entity<Event>()
    .Property(e => e.OccurredAt)
    .HasConversion(new DateTimeTypeConverter(), new DateTimeValueComparer());
```
