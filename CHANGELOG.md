# Changelog

All notable changes to Pure.Primitives.Abstractions.EFCore.Converters are documented here.

Format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

---

## [0.1.0-preview.1.0.0] — 2026-12-18

### Changed

- **Breaking:** `DateTimeTypeConverter` now produces a `DateTime` with
  `DateTimeKind.Utc` instead of `DateTimeKind.Unspecified`, because `IDateTime` means
  a UTC instant. On PostgreSQL, saving to the default column type
  (`timestamp with time zone`) now works; previously it failed. Saving to a column
  explicitly mapped to `timestamp without time zone` now fails: move such columns to
  `timestamp with time zone`, as described in the README.
- **Breaking:** `DateTimeTypeConverter` now converts a loaded value with
  `DateTimeKind.Local` to UTC. Previously it was taken as it is.
- **Breaking:** Updated the `Pure.Primitives` dependency from 3.8.0 to 4.1.0, where
  `Equals` throws `NotSupportedException`. EF Core calls it when you assign a new value
  to a property of a tracked entity, so such properties now need a comparer from
  `Pure.Primitives.Abstractions.EFCore.ValueComparers`.

### Fixed

- **Breaking:** `TimeTypeConverter` and `DateTimeTypeConverter` no longer drop
  `Nanosecond` on save. .NET stores time in 100 ns ticks, so the value is rounded down:
  789 ns becomes 700 ns. A `Nanosecond` above 999 now throws `ArgumentException`;
  previously it was ignored.

## [0.1.0-preview.0.3.0] — 2026-11-11

### Added

- Added .NET 11 (`net11.0`) support, with `Microsoft.EntityFrameworkCore` 11.0.0 for the new target.

### Changed

- Updated the `Pure.Primitives` dependency from 3.7.0 to 3.8.0.
- Maintenance: CI now builds with the .NET 11 SDK; dependency updates.

## [0.1.0-preview.0.2.0] — 2026-10-22

### Added

- The package README is now included in the NuGet package.

### Changed

- Updated the `Pure.Primitives` dependency from 3.6.4 to 3.7.0.
- Assembly and file versions are now derived from the release tag.
- Maintenance: build, CI and test dependency updates.

## [0.1.0-preview.0.1.2] — 2026-05-20

### Changed

- Maintenance release: dependency and build updates.

## [0.1.0-preview.0.1.1] — 2026-05-16

### Changed

- Maintenance release: dependency and build updates.

## [0.1.0-preview.0.1.0] — 2026-02-12

### Added

- EF Core `ValueConverter` implementations mapping `Pure.Primitives.Abstractions`
  interfaces to their underlying .NET primitive types, for use with
  `Microsoft.EntityFrameworkCore`:
  - **`BoolTypeConverter`** — `IBool` ↔ `bool`.
  - **`CharTypeConverter`** — `IChar` ↔ `char`.
  - **`DateTypeConverter`** — `IDate` ↔ `DateOnly`.
  - **`DateTimeTypeConverter`** — `IDateTime` ↔ `System.DateTime`.
  - **`DayOfWeekTypeConverter`** — `IDayOfWeek` ↔ `System.DayOfWeek`.
  - **`DecimalTypeConverter`** — `INumber<decimal>` ↔ `decimal`.
  - **`DoubleTypeConverter`** — `INumber<double>` ↔ `double`.
  - **`FloatTypeConverter`** — `INumber<float>` ↔ `float`.
  - **`GuidTypeConverter`** — `IGuid` ↔ `System.Guid`.
  - **`IntTypeConverter`** — `INumber<int>` ↔ `int`.
  - **`LongTypeConverter`** — `INumber<long>` ↔ `long`.
  - **`ShortTypeConverter`** — `INumber<short>` ↔ `short`.
  - **`StringTypeConverter`** — `IString` ↔ `string`.
  - **`TimeTypeConverter`** — `ITime` ↔ `TimeOnly`.
  - **`UIntTypeConverter`** — `INumber<uint>` ↔ `uint`.
  - **`ULongTypeConverter`** — `INumber<ulong>` ↔ `ulong`.
  - **`UShortTypeConverter`** — `INumber<ushort>` ↔ `ushort`.
- Package targets `net7.0`, `net8.0`, `net9.0`, and `net10.0`, depending on
  `Pure.Primitives` and `Microsoft.EntityFrameworkCore`.
